from datetime import datetime
from src.services.ocr_service import OcrService


class DocumentConverter:
    """
    Converts a PDF file (bytes) to extracted text + structured metadata.

    Only PDF files are in scope per the implementation spec.
    OCR is applied automatically for scanned/image-based pages.
    """

    def __init__(self):
        self._ocr = OcrService()

    def convert(self, file_bytes: bytes, filename: str) -> dict:
        """
        Extracts text and generates metadata for a PDF document.

        Args:
            file_bytes: Raw file content.
            filename:   Original file name (used for metadata and type detection).

        Returns:
            {
                "text": str,
                "ocr_applied": bool,
                "metadata": {
                    "title": str,
                    "source": str,
                    "page_count": int,
                    "conversion_method": "native" | "ocr",
                    "timestamp": str  # ISO-8601
                }
            }

        Raises:
            ValueError: for non-PDF files (out of scope).
            RuntimeError: if extraction fails completely.
        """
        if not filename.lower().endswith(".pdf"):
            raise ValueError(
                f"DocumentConverter only processes PDF files. "
                f"Received: '{filename}'. Non-PDF formats are out of scope."
            )

        result = self._ocr.detect_and_extract(file_bytes, filename)

        conversion_method = "ocr" if result["ocr_applied"] else "native"

        metadata = {
            "title": filename,
            "source": filename,
            "page_count": result["page_count"],
            "conversion_method": conversion_method,
            "timestamp": datetime.now().isoformat(),
        }

        return {
            "text": result["text"],
            "ocr_applied": result["ocr_applied"],
            "metadata": metadata,
        }
