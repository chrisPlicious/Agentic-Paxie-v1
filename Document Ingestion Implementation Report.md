# Document Ingestion, OCR, and Verification — Implementation Report

**Task:** Document Ingestion, OCR, and Verification
**Branch:** feature/document-ocr
**Implementation Date:** 2026-04-11
**Test Run Date:** 2026-04-13
**Test Result:** 46 / 46 passed (1 bug found and fixed during test run)

---

## Table of Contents

1. [Overview](#overview)
2. [New Files Created](#new-files-created)
3. [Modified Files](#modified-files)
4. [Bug Found and Fixed During Testing](#bug-found-and-fixed-during-testing)
5. [Test Suite](#test-suite)
6. [Test Results](#test-results)

---

## Overview

The implementation adds a full document ingestion pipeline to the PAXIE platform. When a PDF is uploaded via `POST /api/documents/AddDocument`, the ASP.NET backend saves the record and immediately calls the Python AI service (`POST /ai/newDocument`), which runs:

1. **OCR detection** — opens the PDF with PyMuPDF; pages with fewer than 50 extractable characters fall back to Tesseract OCR via pdf2image.
2. **Metadata generation** — title, source, page count, conversion method (`native` or `ocr`), and ISO-8601 timestamp.
3. **LLM verification** — generates content-specific questions from the document text, answers them, and scores answer quality. Documents scoring ≥ 0.6 pass.
4. **Conditional indexing** — passing documents are embedded into the vector DB; failing documents are quarantined and logged.
5. **Status write-back** — the ASP.NET backend updates `VerificationStatus`, `OcrApplied`, `ConversionMethod`, `VerificationLog`, and `PageCount` on the `Documents` record.

The new pipeline is **gated by a feature flag** (`document-ocr-pipeline`). When the flag is off, the legacy direct-embedding path is used, enabling zero-downtime rollback.

---

## New Files Created

### `Agentic-RAG-Api/src/services/ocr_service.py`

Detects whether a PDF page is text-based or image-based, and applies Tesseract OCR as fallback for scanned pages.

```python
class OcrService:
    def detect_and_extract(self, file_bytes: bytes, filename: str) -> dict:
        """
        Returns { "text": str, "ocr_applied": bool, "page_count": int }

        - Pages with >= 50 extractable characters → native extraction.
        - Pages below threshold → pdf2image + pytesseract OCR.
        - Non-PDF files raise ValueError immediately.
        - Corrupt/unreadable PDFs raise RuntimeError with context.
        - OCR failure on a single page is caught and logged; pipeline continues.
        """
```

---

### `Agentic-RAG-Api/src/services/document_converter.py`

Wraps `OcrService` and attaches structured metadata to every conversion result.

```python
class DocumentConverter:
    def convert(self, file_bytes: bytes, filename: str) -> dict:
        """
        Returns:
        {
            "text": str,
            "ocr_applied": bool,
            "metadata": {
                "title": str,        # filename
                "source": str,       # filename
                "page_count": int,
                "conversion_method": "native" | "ocr",
                "timestamp": str     # ISO-8601
            }
        }
        Raises ValueError for non-PDF inputs.
        """
```

---

### `Agentic-RAG-Api/src/services/verification_service.py`

Three-prompt LLM pipeline: generate questions → answer them from the document → score answer quality.

```python
_PASS_THRESHOLD = 0.6

class VerificationResult(BaseModel):
    passed: bool
    score: float
    reason: str

class VerificationService:
    async def verify(self, text: str, filename: str) -> VerificationResult:
        """
        1. Guard clause: text shorter than 100 chars fails immediately (score=0.0).
        2. Prompt 1: LLM generates 3 content-specific questions from the document.
        3. Prompt 2: LLM answers each question using only the document text.
        4. Prompt 3: LLM scores answer quality 0.0–1.0.
        5. score >= 0.6 → passed=True; below → passed=False.
        6. Any LLM error is caught and returned as VerificationResult(passed=False).
        """

def _parse_score(raw: str) -> float:
    """
    Extracts first decimal number from LLM response.
    Handles negative values and clamps result to [0.0, 1.0].
    Regex: -?(?:[01](?:\\.\\d+)?|\\d+)
    """
```

---

### `Agentic-RAG-Api/src/services/ingestion_pipeline.py`

Orchestrates the full flow for a single document.

```python
class IngestionPipeline:
    async def run(self, document_id: int) -> dict:
        """
        Returns:
        {
            "status": "ok" | "quarantined" | "error",
            "conversion_method": str,
            "verification_status": str,
            "ocr_applied": bool,
            "reason": str | None
        }

        Flow:
          1. Fetch document bytes + metadata from DB.
          2. DocumentConverter.convert() → text + metadata.
          3. VerificationService.verify() → VerificationResult.
          4a. Passed → EmbeddingService.add_document_with_text() + DB status update.
          4b. Failed → DB status update (Quarantined), no embedding.
          Any exception → returns error dict, does not raise.
        """
```

---

### `ASP.NET-Proof-of-Concept/NPaxAIChatAssistant.Api/Migrations/20260410000000_AddDocumentIngestionFields.cs`

EF Core migration adding the five new columns to the `Documents` table and three columns to `EmbeddingLogs`:

| Table | Column | Type | Default |
|---|---|---|---|
| `Documents` | `OcrApplied` | `bool` | `false` |
| `Documents` | `ConversionMethod` | `nvarchar(max)` | `"native"` |
| `Documents` | `VerificationStatus` | `nvarchar(max)` | `"Pending"` |
| `Documents` | `VerificationLog` | `nvarchar(max)` | `null` |
| `Documents` | `PageCount` | `int` | `0` |
| `EmbeddingLogs` | `OcrApplied` | `bool` | `false` |
| `EmbeddingLogs` | `ConversionMethod` | `nvarchar(max)` | `"native"` |
| `EmbeddingLogs` | `VerificationStatus` | `nvarchar(max)` | `"Pending"` |

---

### `scripts/verify_document.py`

CLI tool for manual QA runs outside the ingestion pipeline. Runs OCR + LLM verification for a given document ID without writing to the vector DB.

```
Usage:
    python scripts/verify_document.py --document-id 42
    python scripts/verify_document.py --document-id 42 --verbose

Exit codes:
    0 → document passed verification
    1 → failed, quarantined, or error
```

---

### `Agentic-RAG-Api/tests/test_ingestion_ac.py`

Full acceptance test suite — 46 unit tests covering all 6 acceptance criteria. See [Test Suite](#test-suite) section below.

---

## Modified Files

### `Agentic-RAG-Api/Dockerfile`

Added `tesseract-ocr` and `poppler-utils` system packages required for OCR fallback.

```dockerfile
RUN apt-get update && apt-get install -y \
    libpq-dev \
    postgresql-client \
    gcc \
    g++ \
    unixodbc \
    unixodbc-dev \
    curl \
    gnupg \
    tesseract-ocr \        # NEW — Tesseract OCR engine
    poppler-utils \        # NEW — pdf2image dependency
    && rm -rf /var/lib/apt/lists/*
```

---

### `Agentic-RAG-Api/requirements.txt`

Added three OCR/PDF libraries.

```
PyMuPDF          # fitz — native PDF text extraction
pdf2image        # converts PDF pages to PIL images for OCR
pytesseract      # Python wrapper for Tesseract OCR engine
```

---

### `Agentic-RAG-Api/src/main.py` — `POST /newDocument`

Replaced the direct embedding call with a feature-flag-gated pipeline dispatch.

```python
@app.post("/newDocument")
async def ingest_new_document(id: int) -> dict:
    try:
        if service.dbAccess.sql_get_feature_flag("document-ocr-pipeline"):
            # New pipeline: OCR fallback → metadata → LLM verification → conditional indexing
            result = await IngestionPipeline().run(document_id=id)
            return result
        else:
            # Legacy path: direct embedding with no verification
            document = service.dbAccess.sql_get_document_by_id(id=id)
            await service.embedder.add_document(DocumentModel(...))
            return {
                "status": "ok",
                "conversion_method": "native",
                "verification_status": "Bypassed",
                "ocr_applied": False,
                "reason": None,
            }
    except Exception as e:
        return { "status": "error", ... }
```

---

### `Agentic-RAG-Api/src/embeddingService.py`

Added `add_document_with_text()` method — accepts pre-extracted text from the pipeline instead of re-extracting from bytes. Logs `OcrApplied`, `ConversionMethod`, and `VerificationStatus` in `EmbeddingLogs`.

```python
async def add_document_with_text(self, document: DocumentModel, text: str, metadata: dict):
    """
    Embeds a document using pre-extracted text from the OCR pipeline.
    Skips internal extraction and goes straight to chunking + vector store.
    Logs observability fields (OcrApplied, ConversionMethod, VerificationStatus)
    to the EmbeddingLogs table.
    """
```

---

### `Agentic-RAG-Api/src/data/databaseAccess.py`

Added two new methods:

**`sql_update_document_ingestion_status`** — writes pipeline results back to the `Documents` table:
```python
def sql_update_document_ingestion_status(
    self, document_id: int, status: str, log: str,
    ocr_applied: bool, page_count: int, conversion_method: str
):
    # UPDATE "Documents"
    # SET "VerificationStatus", "VerificationLog", "OcrApplied", "PageCount", "ConversionMethod"
    # WHERE "DocumentId" = ?
```

**`sql_get_feature_flag`** — reads a feature flag's `IsEnabled` value from the `FeatureFlags` table:
```python
def sql_get_feature_flag(self, flag_name: str) -> bool:
    # SELECT "IsEnabled" FROM "FeatureFlags" WHERE "Name" = ?
```

Also updated `sql_inserted_embedding_log` to write the three new observability columns (`OcrApplied`, `ConversionMethod`, `VerificationStatus`).

---

### `Agentic-RAG-Api/src/model/embedding_log.py`

Added three observability fields with sensible defaults.

```python
class EmbeddingLog(BaseModel):
    # ... existing fields ...
    OcrApplied: bool = False
    ConversionMethod: str = "native"
    VerificationStatus: str = "Pending"
```

---

### `ASP.NET-Proof-of-Concept/.../EFModels/Document.cs`

Added five ingestion tracking fields.

```csharp
public bool OcrApplied { get; set; }
public string ConversionMethod { get; set; } = "native";
public string VerificationStatus { get; set; } = "Pending";
public string? VerificationLog { get; set; }
public int PageCount { get; set; }
```

---

### `ASP.NET-Proof-of-Concept/.../EFModels/EmbeddingLogs.cs`

Added three observability fields mirroring the Python model.

```csharp
public bool OcrApplied { get; set; }
public string ConversionMethod { get; set; } = "native";
public string VerificationStatus { get; set; } = "Pending";
```

---

### `ASP.NET-Proof-of-Concept/.../Dtos/DocumentRequest.cs`

Added `GetDocumentResponse` record exposing all new fields to API consumers, and `IngestionResultDto` to deserialise the Python pipeline response.

```csharp
public sealed record GetDocumentResponse(
    int DocumentId, string FileName, string ProductName,
    FileType DocumentType, DateTime Uploaded, int DocumentTagsId,
    bool IsSensitive,
    bool OcrApplied,           // NEW
    string ConversionMethod,   // NEW
    string VerificationStatus, // NEW
    string? VerificationLog,   // NEW
    int PageCount              // NEW
);

public sealed record IngestionResultDto(
    string Status, string ConversionMethod,
    string VerificationStatus, string? Reason, bool OcrApplied
);
```

---

### `ASP.NET-Proof-of-Concept/.../Mapper/Custom/DocumentMapper.cs`

Updated `ConvertToDto` to include all five new fields in the mapped response.

```csharp
return data.Select(data => new GetDocumentResponse(
    ...,
    OcrApplied:          data.OcrApplied,
    ConversionMethod:    data.ConversionMethod,
    VerificationStatus:  data.VerificationStatus,
    VerificationLog:     data.VerificationLog,
    PageCount:           data.PageCount
));
```

---

### `ASP.NET-Proof-of-Concept/.../Services/Document/DocumentServices.cs`

Added `UpdateIngestionStatusAsync` to write the Python pipeline result back to the document record.

```csharp
public async Task UpdateIngestionStatusAsync(int documentId, IngestionResultDto result)
{
    EFModels.Document? doc = await _documentRepo.GetByIdAsync(documentId);
    if (doc is null) return;

    doc.OcrApplied         = result.OcrApplied;
    doc.ConversionMethod   = result.ConversionMethod;
    doc.VerificationStatus = result.VerificationStatus;
    doc.VerificationLog    = result.Reason;

    await _documentRepo.UpdateAsync(doc);
}
```

---

### `ASP.NET-Proof-of-Concept/.../Services/Document/IDocumentServices.cs`

Added the interface method declaration.

```csharp
Task UpdateIngestionStatusAsync(int documentId, IngestionResultDto result);
```

---

### `ASP.NET-Proof-of-Concept/.../Controllers/DocumentsController.cs` — `AddDocument`

After persisting the document, fires the Python ingestion pipeline and handles failure gracefully (AI failure is non-fatal — document is already saved).

```csharp
[HttpPost("AddDocument")]
public async Task<IActionResult> AddDocument(DocumentRequest documentDto)
{
    DocumentResponse document = await _docService.AddWithTagsAsync(documentDto);

    try
    {
        var httpClient = _httpClientFactory.CreateClient("python-ai");
        var aiResponse = await httpClient.PostAsync($"/newDocument?id={document.Id}", null);

        if (aiResponse.IsSuccessStatusCode)
        {
            var aiResult = await aiResponse.Content.ReadFromJsonAsync<IngestionResultDto>();
            if (aiResult is not null)
                await _docService.UpdateIngestionStatusAsync(document.Id, aiResult);
        }
    }
    catch (Exception aiEx)
    {
        // AI ingestion failure is non-fatal — document is already saved
        Console.WriteLine($"[DocumentsController] AI ingestion error: {aiEx.Message}");
    }

    return Ok(document);
}
```

---

### `ASP.NET-Proof-of-Concept/.../Program.cs`

Registered `IHttpClientFactory` and the named `python-ai` HTTP client for the controller to use when calling the Python AI service.

---

### `ASP.NET-Proof-of-Concept/.../Migrations/AppDbContextModelSnapshot.cs`

Auto-updated by EF Core to reflect all new columns on `Documents` and `EmbeddingLogs`.

---

### `docker-compose.yml`

Minor update ensuring the `python-ai` service rebuild picks up the updated Dockerfile with `tesseract-ocr` and `poppler-utils`.

---

## Bug Found and Fixed During Testing

### `_parse_score` — negative value not clamped to 0.0

**File:** `Agentic-RAG-Api/src/services/verification_service.py` — `_parse_score()`

**Symptom:** `_parse_score("-0.2")` returned `0.2` instead of `0.0`.

**Root cause:** The original regex `\b([01](?:\.\d+)?|\.\d+)\b` uses a word boundary (`\b`) anchor before the digit. When the input is `-0.2`, the regex matched `0.2` (skipping the minus sign), so the value was never negative and the `max(0.0, ...)` clamp had nothing to fix.

**Fix:**

```python
# Before (bug)
match = re.search(r"\b([01](?:\.\d+)?|\.\d+)\b", raw)
if match:
    value = float(match.group(1))
    return max(0.0, min(1.0, value))

# After (fixed)
match = re.search(r"-?(?:[01](?:\.\d+)?|\.\d+)", raw)
if match:
    value = float(match.group(0))
    return max(0.0, min(1.0, value))
```

The updated pattern `-?(?:...)` captures the optional leading minus sign as part of the matched string, so `-0.2` is correctly parsed as `-0.2` and then clamped to `0.0`.

---

## Test Suite

**File:** `Agentic-RAG-Api/tests/test_ingestion_ac.py`

Tests are grouped by acceptance criterion and run entirely with mocks — no live database or LLM calls required.

### AC1 — PDF Ingestion & OCR Fallback

| Class | Test | What it verifies |
|---|---|---|
| `TestOcrServiceNonPdf` | `test_docx_raises_value_error` | `.docx` input raises `ValueError` mentioning "PDF" |
| | `test_txt_raises_value_error` | `.txt` input raises `ValueError` |
| | `test_no_extension_raises_value_error` | File with no extension raises `ValueError` |
| `TestOcrServiceNativePath` | `test_two_text_pages_no_ocr` | Text-rich pages use native extraction; `ocr_applied=False` |
| | `test_page_count_matches_document` | `page_count` matches actual PDF page count |
| | `test_text_joined_across_pages` | Text from all pages appears in output |
| `TestOcrServiceOcrFallback` | `test_scanned_page_sets_ocr_flag` | Image-based page triggers Tesseract; `ocr_applied=True` |
| | `test_mixed_pages_ocr_flag_true` | One native + one scanned page → `ocr_applied=True` |
| | `test_ocr_engine_failure_per_page_does_not_crash` | OCR failure on a page is caught; pipeline continues |
| | `test_corrupt_pdf_raises_runtime_error` | Unreadable PDF raises `RuntimeError` with filename in message |

### AC2 — Metadata Generation on Conversion

| Class | Test | What it verifies |
|---|---|---|
| `TestDocumentConverter` | `test_rejects_non_pdf` | Non-PDF raises `ValueError` |
| | `test_all_metadata_keys_present` | All 5 keys (`title`, `source`, `page_count`, `conversion_method`, `timestamp`) present |
| | `test_conversion_method_native_when_no_ocr` | `conversion_method = "native"` when `ocr_applied=False` |
| | `test_conversion_method_ocr_when_ocr_applied` | `conversion_method = "ocr"` when `ocr_applied=True` |
| | `test_page_count_in_metadata_matches_ocr_result` | `page_count` passed through accurately |
| | `test_timestamp_is_iso8601_string` | `timestamp` parses as valid ISO-8601 |
| | `test_source_and_title_equal_filename` | `title` and `source` both equal the input filename |

### AC3 — LLM-Based Verification via Realistic Questions

| Class | Test | What it verifies |
|---|---|---|
| `TestScoreParsing` | `test_plain_decimal` | `"0.85"` → `0.85` |
| | `test_integer_one` | `"1"` → `1.0` |
| | `test_zero` | `"0.0"` → `0.0` |
| | `test_clamped_above_one` | `"1.5"` → `1.0` (clamped) |
| | `test_clamped_below_zero` | `"-0.2"` → `0.0` (clamped) ← **bug fixed here** |
| | `test_garbage_returns_zero` | Non-numeric LLM response → `0.0` |
| | `test_extracts_from_sentence` | Score extracted from surrounding prose |
| `TestVerificationService` | `test_pass_when_score_meets_threshold` | Score ≥ 0.6 → `passed=True` |
| | `test_fail_when_score_below_threshold` | Score < 0.6 → `passed=False` |
| | `test_empty_document_fails_without_llm_call` | Short text fails immediately; LLM not called |
| | `test_llm_timeout_returns_fail_not_exception` | LLM timeout → `VerificationResult`, no exception raised |
| | `test_result_has_non_empty_reason` | `reason` is always a non-empty string |
| | `test_score_exactly_at_threshold_passes` | Score exactly 0.6 → `passed=True` (boundary case) |

### AC4 — Conditional Acceptance into Vector Database

| Class | Test | What it verifies |
|---|---|---|
| `TestIngestionPipeline` | `test_passed_document_is_embedded` | Passed doc is sent to `add_document_with_text` |
| | `test_failed_document_is_quarantined_not_embedded` | Failed doc is NOT embedded; status = `"quarantined"` |
| | `test_ocr_applied_flag_propagated_in_response` | `ocr_applied=True` visible in pipeline response |
| | `test_response_schema_has_all_required_keys` | Response always has all 5 required keys |

### AC5 — Data Preparation & Cleansing Tracked as Service Activity

| Class | Test | What it verifies |
|---|---|---|
| `TestIngestionPipeline` | `test_db_status_updated_with_correct_fields_on_pass` | All 5 fields written to DB with correct values on pass |
| | `test_db_status_updated_with_correct_fields_on_quarantine` | All 5 fields written to DB with correct values on quarantine |

### AC6 — Edge Case Handling & Observability

| Class | Test | What it verifies |
|---|---|---|
| `TestIngestionPipeline` | `test_missing_document_returns_error_dict` | Missing document → error dict, no exception raised |
| | `test_db_connection_error_does_not_propagate` | DB failure → error dict, pipeline isolated |
| | `test_converter_error_does_not_propagate` | Converter crash → error dict, other docs unaffected |
| `TestOcrServiceOcrFallback` | `test_ocr_engine_failure_per_page_does_not_crash` | Per-page OCR failure is caught and logged |
| | `test_corrupt_pdf_raises_runtime_error` | Unreadable PDF surfaces a descriptive error |
| `TestVerificationService` | `test_llm_timeout_returns_fail_not_exception` | LLM timeout does not propagate as exception |

### Observability Fields

| Class | Test | What it verifies |
|---|---|---|
| `TestEmbeddingLogObservabilityFields` | `test_ocr_applied_defaults_false` | Default `OcrApplied = False` |
| | `test_conversion_method_defaults_native` | Default `ConversionMethod = "native"` |
| | `test_verification_status_defaults_pending` | Default `VerificationStatus = "Pending"` |
| | `test_can_set_ocr_applied_true` | Field can be set to `True` |
| | `test_can_set_conversion_method_ocr` | Field can be set to `"ocr"` |
| | `test_can_set_verification_status_passed` | Field can be set to `"Passed"` |
| | `test_can_set_verification_status_quarantined` | Field can be set to `"Quarantined"` |

---

## Test Results

Tests were run inside the `npax-python-local` Docker container (Python 3.13.5, pytest 9.0.3).

```
platform linux -- Python 3.13.5, pytest-9.0.3, pluggy-1.6.0
rootdir: /app

collected 46 items

tests/test_ingestion_ac.py::TestOcrServiceNonPdf::test_docx_raises_value_error PASSED
tests/test_ingestion_ac.py::TestOcrServiceNonPdf::test_no_extension_raises_value_error PASSED
tests/test_ingestion_ac.py::TestOcrServiceNonPdf::test_txt_raises_value_error PASSED
tests/test_ingestion_ac.py::TestOcrServiceNativePath::test_page_count_matches_document PASSED
tests/test_ingestion_ac.py::TestOcrServiceNativePath::test_text_joined_across_pages PASSED
tests/test_ingestion_ac.py::TestOcrServiceNativePath::test_two_text_pages_no_ocr PASSED
tests/test_ingestion_ac.py::TestOcrServiceOcrFallback::test_corrupt_pdf_raises_runtime_error PASSED
tests/test_ingestion_ac.py::TestOcrServiceOcrFallback::test_mixed_pages_ocr_flag_true PASSED
tests/test_ingestion_ac.py::TestOcrServiceOcrFallback::test_ocr_engine_failure_per_page_does_not_crash PASSED
tests/test_ingestion_ac.py::TestOcrServiceOcrFallback::test_scanned_page_sets_ocr_flag PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_all_metadata_keys_present PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_conversion_method_native_when_no_ocr PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_conversion_method_ocr_when_ocr_applied PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_page_count_in_metadata_matches_ocr_result PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_rejects_non_pdf PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_source_and_title_equal_filename PASSED
tests/test_ingestion_ac.py::TestDocumentConverter::test_timestamp_is_iso8601_string PASSED
tests/test_ingestion_ac.py::TestScoreParsing::test_clamped_above_one PASSED
tests/test_ingestion_ac.py::TestScoreParsing::test_clamped_below_zero PASSED     ← fixed
tests/test_ingestion_ac.py::TestScoreParsing::test_extracts_from_sentence PASSED
tests/test_ingestion_ac.py::TestScoreParsing::test_garbage_returns_zero PASSED
tests/test_ingestion_ac.py::TestScoreParsing::test_integer_one PASSED
tests/test_ingestion_ac.py::TestScoreParsing::test_plain_decimal PASSED
tests/test_ingestion_ac.py::TestScoreParsing::test_zero PASSED
tests/test_ingestion_ac.py::TestVerificationService::test_empty_document_fails_without_llm_call PASSED
tests/test_ingestion_ac.py::TestVerificationService::test_fail_when_score_below_threshold PASSED
tests/test_ingestion_ac.py::TestVerificationService::test_llm_timeout_returns_fail_not_exception PASSED
tests/test_ingestion_ac.py::TestVerificationService::test_pass_when_score_meets_threshold PASSED
tests/test_ingestion_ac.py::TestVerificationService::test_result_has_non_empty_reason PASSED
tests/test_ingestion_ac.py::TestVerificationService::test_score_exactly_at_threshold_passes PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_converter_error_does_not_propagate PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_db_connection_error_does_not_propagate PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_db_status_updated_with_correct_fields_on_pass PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_db_status_updated_with_correct_fields_on_quarantine PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_failed_document_is_quarantined_not_embedded PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_missing_document_returns_error_dict PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_ocr_applied_flag_propagated_in_response PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_passed_document_is_embedded PASSED
tests/test_ingestion_ac.py::TestIngestionPipeline::test_response_schema_has_all_required_keys PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_can_set_conversion_method_ocr PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_can_set_ocr_applied_true PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_can_set_verification_status_passed PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_can_set_verification_status_quarantined PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_conversion_method_defaults_native PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_ocr_applied_defaults_false PASSED
tests/test_ingestion_ac.py::TestEmbeddingLogObservabilityFields::test_verification_status_defaults_pending PASSED

======================== 46 passed, 5 warnings in 7.39s ========================
```

> **Warnings** (5): Deprecation notices from the PyMuPDF (`fitz`) C extension about built-in types `SwigPyPacked`, `SwigPyObject`, and `swigvarlink` having no `__module__` attribute. These are harmless and come from the library itself, not our code.

### Summary

| Metric | Value |
|---|---|
| Total tests | 46 |
| Passed | 46 |
| Failed | 0 |
| Bugs found | 1 (`_parse_score` negative clamping) |
| Bugs fixed | 1 |
| Acceptance criteria covered | AC1, AC2, AC3, AC4, AC5, AC6 |
