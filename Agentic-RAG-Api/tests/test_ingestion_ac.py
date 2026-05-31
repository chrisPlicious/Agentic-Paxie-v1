"""
tests/test_ingestion_ac.py
--------------------------
Unit tests for the Document Ingestion, OCR, and Verification implementation.

Covers every acceptance criterion from the task spec:
  AC1 — PDF ingestion & OCR fallback
  AC2 — Metadata generation on conversion
  AC3 — LLM-based verification via realistic questions
  AC4 — Conditional acceptance into vector database
  AC5 — Data preparation & cleansing tracked as service activity
  AC6 — Edge case handling & observability (error isolation)

Run inside the python-ai container:
    python -m pytest tests/test_ingestion_ac.py -v
"""

import asyncio
import sys
import os
import unittest
from unittest.mock import MagicMock, patch, AsyncMock
from datetime import datetime

# ── make sure src/ is importable (container CWD is /app) ─────────────────────
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def run(coro):
    """Run an async coroutine synchronously for unittest."""
    return asyncio.run(coro)


# =============================================================================
# AC1 + AC2 — OcrService & DocumentConverter
# =============================================================================

class TestOcrServiceNonPdf(unittest.TestCase):
    """AC1: Non-PDF files are rejected immediately with a descriptive error."""

    def test_docx_raises_value_error(self):
        from src.services.ocr_service import OcrService
        with self.assertRaises(ValueError) as ctx:
            OcrService().detect_and_extract(b"data", "report.docx")
        self.assertIn("PDF", str(ctx.exception))

    def test_txt_raises_value_error(self):
        from src.services.ocr_service import OcrService
        with self.assertRaises(ValueError):
            OcrService().detect_and_extract(b"data", "notes.txt")

    def test_no_extension_raises_value_error(self):
        from src.services.ocr_service import OcrService
        with self.assertRaises(ValueError):
            OcrService().detect_and_extract(b"data", "no_extension")


class TestOcrServiceNativePath(unittest.TestCase):
    """AC1: Text-rich pages use native extraction; ocr_applied stays False."""

    @patch("src.services.ocr_service.fitz")
    def test_two_text_pages_no_ocr(self, mock_fitz):
        pages = [MagicMock(), MagicMock()]
        for p in pages:
            p.get_text.return_value = "a" * 100  # > _TEXT_THRESHOLD (50)
        mock_doc = MagicMock()
        mock_doc.__len__.return_value = 2
        mock_doc.__getitem__.side_effect = lambda i: pages[i]
        mock_fitz.open.return_value = mock_doc

        from src.services.ocr_service import OcrService
        result = OcrService().detect_and_extract(b"fake", "doc.pdf")

        self.assertFalse(result["ocr_applied"])
        self.assertEqual(result["page_count"], 2)
        # Both pages' text should appear in output
        self.assertIn("a" * 100, result["text"])

    @patch("src.services.ocr_service.fitz")
    def test_page_count_matches_document(self, mock_fitz):
        page = MagicMock()
        page.get_text.return_value = "x" * 200
        mock_doc = MagicMock()
        mock_doc.__len__.return_value = 5
        mock_doc.__getitem__.return_value = page
        mock_fitz.open.return_value = mock_doc

        from src.services.ocr_service import OcrService
        result = OcrService().detect_and_extract(b"fake", "big.pdf")
        self.assertEqual(result["page_count"], 5)

    @patch("src.services.ocr_service.fitz")
    def test_text_joined_across_pages(self, mock_fitz):
        pages = [MagicMock(), MagicMock()]
        pages[0].get_text.return_value = "Page one content " * 5
        pages[1].get_text.return_value = "Page two content " * 5
        mock_doc = MagicMock()
        mock_doc.__len__.return_value = 2
        mock_doc.__getitem__.side_effect = lambda i: pages[i]
        mock_fitz.open.return_value = mock_doc

        from src.services.ocr_service import OcrService
        result = OcrService().detect_and_extract(b"fake", "doc.pdf")
        self.assertIn("Page one content", result["text"])
        self.assertIn("Page two content", result["text"])


class TestOcrServiceOcrFallback(unittest.TestCase):
    """AC1: Image-based pages (below character threshold) trigger Tesseract OCR."""

    @patch("src.services.ocr_service.pytesseract")
    @patch("src.services.ocr_service.convert_from_bytes")
    @patch("src.services.ocr_service.fitz")
    def test_scanned_page_sets_ocr_flag(self, mock_fitz, mock_convert, mock_tess):
        page = MagicMock()
        page.get_text.return_value = "tiny"  # 4 chars < 50 → OCR triggered
        mock_doc = MagicMock()
        mock_doc.__len__.return_value = 1
        mock_doc.__getitem__.return_value = page
        mock_fitz.open.return_value = mock_doc

        mock_convert.return_value = [MagicMock()]
        mock_tess.image_to_string.return_value = "Extracted OCR text from scanned page."

        from src.services.ocr_service import OcrService
        result = OcrService().detect_and_extract(b"fake", "scanned.pdf")

        self.assertTrue(result["ocr_applied"])
        self.assertIn("Extracted OCR text", result["text"])

    @patch("src.services.ocr_service.pytesseract")
    @patch("src.services.ocr_service.convert_from_bytes")
    @patch("src.services.ocr_service.fitz")
    def test_mixed_pages_ocr_flag_true(self, mock_fitz, mock_convert, mock_tess):
        """One native page + one scanned page → ocr_applied = True overall."""
        p0 = MagicMock()
        p0.get_text.return_value = "N" * 100  # native
        p1 = MagicMock()
        p1.get_text.return_value = ""  # scanned
        mock_doc = MagicMock()
        mock_doc.__len__.return_value = 2
        mock_doc.__getitem__.side_effect = lambda i: [p0, p1][i]
        mock_fitz.open.return_value = mock_doc

        mock_convert.return_value = [MagicMock()]
        mock_tess.image_to_string.return_value = "OCR page text."

        from src.services.ocr_service import OcrService
        result = OcrService().detect_and_extract(b"fake", "mixed.pdf")
        self.assertTrue(result["ocr_applied"])

    @patch("src.services.ocr_service.pytesseract")
    @patch("src.services.ocr_service.convert_from_bytes")
    @patch("src.services.ocr_service.fitz")
    def test_ocr_engine_failure_per_page_does_not_crash(self, mock_fitz, mock_convert, mock_tess):
        """AC6: OCR failure on one page is logged, does not halt the pipeline."""
        page = MagicMock()
        page.get_text.return_value = ""  # triggers OCR
        mock_doc = MagicMock()
        mock_doc.__len__.return_value = 1
        mock_doc.__getitem__.return_value = page
        mock_fitz.open.return_value = mock_doc

        mock_convert.side_effect = Exception("Tesseract not found")

        from src.services.ocr_service import OcrService
        # Must not raise — page gets empty string, pipeline continues
        result = OcrService().detect_and_extract(b"fake", "broken.pdf")
        self.assertTrue(result["ocr_applied"])   # flag set before the try
        self.assertEqual(result["text"], "")     # no text extracted but no crash

    @patch("src.services.ocr_service.fitz")
    def test_corrupt_pdf_raises_runtime_error(self, mock_fitz):
        """AC6: Unreadable PDF raises RuntimeError with context."""
        mock_fitz.open.side_effect = Exception("invalid PDF header")

        from src.services.ocr_service import OcrService
        with self.assertRaises(RuntimeError) as ctx:
            OcrService().detect_and_extract(b"garbage", "corrupt.pdf")
        self.assertIn("corrupt.pdf", str(ctx.exception))


# =============================================================================
# AC2 — DocumentConverter metadata generation
# =============================================================================

class TestDocumentConverter(unittest.TestCase):
    """AC2: Structured metadata is generated on every successful conversion."""

    def test_rejects_non_pdf(self):
        from src.services.document_converter import DocumentConverter
        with self.assertRaises(ValueError) as ctx:
            DocumentConverter().convert(b"data", "spreadsheet.xlsx")
        self.assertIn("PDF", str(ctx.exception))

    @patch("src.services.document_converter.OcrService")
    def test_all_metadata_keys_present(self, mock_ocr_cls):
        mock_ocr_cls.return_value.detect_and_extract.return_value = {
            "text": "Document content.", "ocr_applied": False, "page_count": 4,
        }
        from src.services.document_converter import DocumentConverter
        result = DocumentConverter().convert(b"fake", "report.pdf")
        meta = result["metadata"]
        for key in ("title", "source", "page_count", "conversion_method", "timestamp"):
            self.assertIn(key, meta, msg=f"Missing metadata key: {key}")

    @patch("src.services.document_converter.OcrService")
    def test_conversion_method_native_when_no_ocr(self, mock_ocr_cls):
        mock_ocr_cls.return_value.detect_and_extract.return_value = {
            "text": "native text", "ocr_applied": False, "page_count": 1,
        }
        from src.services.document_converter import DocumentConverter
        result = DocumentConverter().convert(b"fake", "doc.pdf")
        self.assertEqual(result["metadata"]["conversion_method"], "native")
        self.assertFalse(result["ocr_applied"])

    @patch("src.services.document_converter.OcrService")
    def test_conversion_method_ocr_when_ocr_applied(self, mock_ocr_cls):
        mock_ocr_cls.return_value.detect_and_extract.return_value = {
            "text": "ocr text", "ocr_applied": True, "page_count": 2,
        }
        from src.services.document_converter import DocumentConverter
        result = DocumentConverter().convert(b"fake", "scan.pdf")
        self.assertEqual(result["metadata"]["conversion_method"], "ocr")
        self.assertTrue(result["ocr_applied"])

    @patch("src.services.document_converter.OcrService")
    def test_page_count_in_metadata_matches_ocr_result(self, mock_ocr_cls):
        mock_ocr_cls.return_value.detect_and_extract.return_value = {
            "text": "content", "ocr_applied": False, "page_count": 7,
        }
        from src.services.document_converter import DocumentConverter
        result = DocumentConverter().convert(b"fake", "doc.pdf")
        self.assertEqual(result["metadata"]["page_count"], 7)

    @patch("src.services.document_converter.OcrService")
    def test_timestamp_is_iso8601_string(self, mock_ocr_cls):
        mock_ocr_cls.return_value.detect_and_extract.return_value = {
            "text": "text", "ocr_applied": False, "page_count": 1,
        }
        from src.services.document_converter import DocumentConverter
        result = DocumentConverter().convert(b"fake", "doc.pdf")
        # Should parse without error
        datetime.fromisoformat(result["metadata"]["timestamp"])

    @patch("src.services.document_converter.OcrService")
    def test_source_and_title_equal_filename(self, mock_ocr_cls):
        mock_ocr_cls.return_value.detect_and_extract.return_value = {
            "text": "text", "ocr_applied": False, "page_count": 1,
        }
        from src.services.document_converter import DocumentConverter
        result = DocumentConverter().convert(b"fake", "my_file.pdf")
        self.assertEqual(result["metadata"]["title"], "my_file.pdf")
        self.assertEqual(result["metadata"]["source"], "my_file.pdf")


# =============================================================================
# AC3 — VerificationService: LLM-based quality check
# =============================================================================

class TestScoreParsing(unittest.TestCase):
    """AC3: Score parsing from LLM response is robust to varied formats."""

    def _parse(self, raw):
        from src.services.verification_service import _parse_score
        return _parse_score(raw)

    def test_plain_decimal(self):
        self.assertAlmostEqual(self._parse("0.85"), 0.85)

    def test_integer_one(self):
        self.assertAlmostEqual(self._parse("1"), 1.0)

    def test_zero(self):
        self.assertAlmostEqual(self._parse("0.0"), 0.0)

    def test_clamped_above_one(self):
        self.assertAlmostEqual(self._parse("1.5"), 1.0)

    def test_clamped_below_zero(self):
        self.assertAlmostEqual(self._parse("-0.2"), 0.0)

    def test_garbage_returns_zero(self):
        self.assertAlmostEqual(self._parse("no score here"), 0.0)

    def test_extracts_from_sentence(self):
        self.assertAlmostEqual(self._parse("I rate this 0.75 out of 1.0"), 0.75)


class TestVerificationService(unittest.TestCase):
    """AC3: Verification produces pass/fail with score and reason."""

    _LONG_TEXT = "This is a well-structured paragraph of document content. " * 20

    def _mock_llm(self, q="1. What is X?", a="X is Y.", score="0.80"):
        llm = MagicMock()
        llm.ainvoke = AsyncMock(side_effect=[
            MagicMock(content=q),
            MagicMock(content=a),
            MagicMock(content=score),
        ])
        return llm

    def _creds(self):
        from src.model.credentials import AuthAICredentials
        return AuthAICredentials(
            Provider="test", ModelName="test-model", Temperature=0.5,
            ApiKey="key", Endpoint=None, Version=None, ServiceProviderId=1,
        )

    @patch("src.services.verification_service.AIProviderFactory")
    def test_pass_when_score_meets_threshold(self, mock_factory):
        mock_factory.create_llm.return_value.get_llm.return_value = self._mock_llm(score="0.80")
        from src.services.verification_service import VerificationService
        result = run(VerificationService(self._creds()).verify(self._LONG_TEXT, "doc.pdf"))
        self.assertTrue(result.passed)
        self.assertGreaterEqual(result.score, 0.6)

    @patch("src.services.verification_service.AIProviderFactory")
    def test_fail_when_score_below_threshold(self, mock_factory):
        mock_factory.create_llm.return_value.get_llm.return_value = self._mock_llm(score="0.40")
        from src.services.verification_service import VerificationService
        result = run(VerificationService(self._creds()).verify(self._LONG_TEXT, "doc.pdf"))
        self.assertFalse(result.passed)
        self.assertAlmostEqual(result.score, 0.40)

    @patch("src.services.verification_service.AIProviderFactory")
    def test_empty_document_fails_without_llm_call(self, mock_factory):
        """AC3: Guard clause — empty/too-short document fails immediately."""
        llm = MagicMock()
        llm.ainvoke = AsyncMock()
        mock_factory.create_llm.return_value.get_llm.return_value = llm
        from src.services.verification_service import VerificationService
        result = run(VerificationService(self._creds()).verify("short.", "doc.pdf"))
        self.assertFalse(result.passed)
        self.assertEqual(result.score, 0.0)
        llm.ainvoke.assert_not_called()

    @patch("src.services.verification_service.AIProviderFactory")
    def test_llm_timeout_returns_fail_not_exception(self, mock_factory):
        """AC6: LLM error during verification returns VerificationResult, does not raise."""
        llm = MagicMock()
        llm.ainvoke = AsyncMock(side_effect=TimeoutError("LLM timeout"))
        mock_factory.create_llm.return_value.get_llm.return_value = llm
        from src.services.verification_service import VerificationService
        result = run(VerificationService(self._creds()).verify(self._LONG_TEXT, "doc.pdf"))
        self.assertFalse(result.passed)
        self.assertIn("LLM timeout", result.reason)

    @patch("src.services.verification_service.AIProviderFactory")
    def test_result_has_non_empty_reason(self, mock_factory):
        mock_factory.create_llm.return_value.get_llm.return_value = self._mock_llm(score="0.75")
        from src.services.verification_service import VerificationService
        result = run(VerificationService(self._creds()).verify(self._LONG_TEXT, "doc.pdf"))
        self.assertIsInstance(result.reason, str)
        self.assertGreater(len(result.reason), 0)

    @patch("src.services.verification_service.AIProviderFactory")
    def test_score_exactly_at_threshold_passes(self, mock_factory):
        """Boundary: score == 0.6 should pass."""
        mock_factory.create_llm.return_value.get_llm.return_value = self._mock_llm(score="0.6")
        from src.services.verification_service import VerificationService
        result = run(VerificationService(self._creds()).verify(self._LONG_TEXT, "doc.pdf"))
        self.assertTrue(result.passed)


# =============================================================================
# AC4 + AC5 + AC6 — IngestionPipeline end-to-end
# =============================================================================

class TestIngestionPipeline(unittest.TestCase):
    """AC4/AC5/AC6: Full pipeline orchestration, DB tracking, error isolation."""

    def _doc_row(self):
        # (DocumentId, FileName, ProductName, InterpretedContent, DocumentType, Data, ...)
        return (1, "test.pdf", "ProductA", None, "PDF", b"pdf_bytes_here")

    def _converted(self, ocr=False):
        return {
            "text": "Document content. " * 50,
            "ocr_applied": ocr,
            "metadata": {
                "title": "test.pdf",
                "source": "test.pdf",
                "page_count": 3,
                "conversion_method": "ocr" if ocr else "native",
                "timestamp": datetime.now().isoformat(),
            },
        }

    def _mock_verification(self, passed: bool, score=0.85):
        vs = MagicMock()
        vs.verify = AsyncMock(return_value=MagicMock(
            passed=passed,
            score=score,
            reason="Good quality" if passed else "Low quality content",
        ))
        return vs

    # ── AC4: conditional embedding ─────────────────────────────────────────────

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_passed_document_is_embedded(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC4: Document that passes verification is sent to the vector DB."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_svc.dbAccess.sql_update_document_ingestion_status.return_value = True
        mock_svc.embedder.add_document_with_text = AsyncMock()
        mock_conv_cls.return_value.convert.return_value = self._converted()
        mock_build_vs.return_value = self._mock_verification(passed=True)

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(1))

        self.assertEqual(result["status"], "ok")
        self.assertEqual(result["verification_status"], "Passed")
        mock_svc.embedder.add_document_with_text.assert_awaited_once()

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_failed_document_is_quarantined_not_embedded(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC4: Document that fails verification is quarantined, NOT indexed."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_svc.dbAccess.sql_update_document_ingestion_status.return_value = True
        mock_svc.embedder.add_document_with_text = AsyncMock()
        mock_conv_cls.return_value.convert.return_value = self._converted()
        mock_build_vs.return_value = self._mock_verification(passed=False, score=0.30)

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(1))

        self.assertEqual(result["status"], "quarantined")
        self.assertEqual(result["verification_status"], "Quarantined")
        mock_svc.embedder.add_document_with_text.assert_not_awaited()

    # ── AC5: pipeline effort tracking ─────────────────────────────────────────

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_db_status_updated_with_correct_fields_on_pass(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC5: Ingestion effort tracked — correct fields written to DB on pass."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_svc.dbAccess.sql_update_document_ingestion_status.return_value = True
        mock_svc.embedder.add_document_with_text = AsyncMock()
        mock_conv_cls.return_value.convert.return_value = self._converted(ocr=True)
        mock_build_vs.return_value = self._mock_verification(passed=True)

        from src.services.ingestion_pipeline import IngestionPipeline
        run(IngestionPipeline().run(1))

        mock_svc.dbAccess.sql_update_document_ingestion_status.assert_called_once_with(
            document_id=1,
            status="Passed",
            log="Good quality",
            ocr_applied=True,
            page_count=3,
            conversion_method="ocr",
        )

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_db_status_updated_with_correct_fields_on_quarantine(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC5: Quarantine event is tracked in DB with reason."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_svc.dbAccess.sql_update_document_ingestion_status.return_value = True
        mock_svc.embedder.add_document_with_text = AsyncMock()
        mock_conv_cls.return_value.convert.return_value = self._converted()
        mock_build_vs.return_value = self._mock_verification(passed=False, score=0.20)

        from src.services.ingestion_pipeline import IngestionPipeline
        run(IngestionPipeline().run(1))

        mock_svc.dbAccess.sql_update_document_ingestion_status.assert_called_once_with(
            document_id=1,
            status="Quarantined",
            log="Low quality content",
            ocr_applied=False,
            page_count=3,
            conversion_method="native",
        )

    # ── AC6: error handling & observability ───────────────────────────────────

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_missing_document_returns_error_dict(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC6: Document not found → error dict returned, no exception raised."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = None

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(999))

        self.assertEqual(result["status"], "error")
        self.assertIn("not found", result["reason"].lower())

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_db_connection_error_does_not_propagate(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC6: DB failure is caught; pipeline returns error dict without raising."""
        mock_svc.dbAccess.sql_get_document_by_id.side_effect = RuntimeError("DB connection lost")

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(1))  # Must NOT raise

        self.assertEqual(result["status"], "error")
        self.assertIn("DB connection lost", result["reason"])

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_converter_error_does_not_propagate(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC6: Converter failure is isolated to the document; returns error dict."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_conv_cls.return_value.convert.side_effect = RuntimeError("fitz crash")

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(1))

        self.assertEqual(result["status"], "error")
        self.assertIn("fitz crash", result["reason"])

    # ── AC1 integration: OCR flag propagated through pipeline ─────────────────

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_ocr_applied_flag_propagated_in_response(self, mock_svc, mock_conv_cls, mock_build_vs):
        """AC1 + AC4: ocr_applied=True is visible in the pipeline response."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_svc.dbAccess.sql_update_document_ingestion_status.return_value = True
        mock_svc.embedder.add_document_with_text = AsyncMock()
        mock_conv_cls.return_value.convert.return_value = self._converted(ocr=True)
        mock_build_vs.return_value = self._mock_verification(passed=True)

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(1))

        self.assertTrue(result["ocr_applied"])
        self.assertEqual(result["conversion_method"], "ocr")

    @patch("src.services.ingestion_pipeline._build_verification_service")
    @patch("src.services.ingestion_pipeline.DocumentConverter")
    @patch("src.services.ingestion_pipeline.service")
    def test_response_schema_has_all_required_keys(self, mock_svc, mock_conv_cls, mock_build_vs):
        """API contract: response always contains status, conversion_method,
        verification_status, ocr_applied, reason."""
        mock_svc.dbAccess.sql_get_document_by_id.return_value = self._doc_row()
        mock_svc.dbAccess.sql_update_document_ingestion_status.return_value = True
        mock_svc.embedder.add_document_with_text = AsyncMock()
        mock_conv_cls.return_value.convert.return_value = self._converted()
        mock_build_vs.return_value = self._mock_verification(passed=True)

        from src.services.ingestion_pipeline import IngestionPipeline
        result = run(IngestionPipeline().run(1))

        for key in ("status", "conversion_method", "verification_status", "ocr_applied", "reason"):
            self.assertIn(key, result, msg=f"Missing key in pipeline response: {key}")


# =============================================================================
# EmbeddingLog model — observability fields (AC: logging)
# =============================================================================

class TestEmbeddingLogObservabilityFields(unittest.TestCase):
    """New fields on EmbeddingLog are present with correct defaults."""

    def _make_log(self, **kwargs):
        from src.model.embedding_log import EmbeddingLog
        defaults = dict(
            ProductName="P", DocumentName="D", EmbeddingModel="emb",
            LLMModel="llm", TextTokenCount=100.0, ImageTextTokenInput=0.0,
            ImageTextTokenOutput=0.0, TimeStamp=datetime.now(),
            EmbeddingProviderId=1, LLMProviderId=1,
        )
        defaults.update(kwargs)
        return EmbeddingLog(**defaults)

    def test_ocr_applied_defaults_false(self):
        self.assertFalse(self._make_log().OcrApplied)

    def test_conversion_method_defaults_native(self):
        self.assertEqual(self._make_log().ConversionMethod, "native")

    def test_verification_status_defaults_pending(self):
        self.assertEqual(self._make_log().VerificationStatus, "Pending")

    def test_can_set_ocr_applied_true(self):
        self.assertTrue(self._make_log(OcrApplied=True).OcrApplied)

    def test_can_set_conversion_method_ocr(self):
        self.assertEqual(self._make_log(ConversionMethod="ocr").ConversionMethod, "ocr")

    def test_can_set_verification_status_passed(self):
        self.assertEqual(self._make_log(VerificationStatus="Passed").VerificationStatus, "Passed")

    def test_can_set_verification_status_quarantined(self):
        self.assertEqual(self._make_log(VerificationStatus="Quarantined").VerificationStatus, "Quarantined")


if __name__ == "__main__":
    unittest.main(verbosity=2)
