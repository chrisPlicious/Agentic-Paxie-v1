import io
import fitz  # PyMuPDF
import pytesseract
from pdf2image import convert_from_bytes

# Minimum character count per page to consider it text-based (not scanned)
_TEXT_THRESHOLD = 50


class OcrService:
    """Detects scanned PDF pages and applies Tesseract OCR as fallback."""

    def detect_and_extract(self, file_bytes: bytes, filename: str) -> dict:
        """
        Extracts text from a PDF.

        For each page:
        - If extractable text >= _TEXT_THRESHOLD chars → native extraction.
        - If below threshold → OCR via pdf2image + pytesseract.

        Returns:
            {
                "text": str,
                "ocr_applied": bool,
                "page_count": int
            }

        Raises:
            ValueError: if the file is not a PDF.
        """
        if not filename.lower().endswith(".pdf"):
            raise ValueError(f"OcrService only handles PDF files, got: {filename}")

        try:
            doc = fitz.open(stream=file_bytes, filetype="pdf")
        except Exception as e:
            raise RuntimeError(f"Failed to open PDF '{filename}': {e}") from e

        page_count = len(doc)
        text_parts: list[str] = []
        ocr_applied = False

        for page_index in range(page_count):
            page = doc[page_index]
            native_text = page.get_text().strip()

            if len(native_text) >= _TEXT_THRESHOLD:
                text_parts.append(native_text)
            else:
                # Page is image-based — fall back to OCR
                ocr_applied = True
                try:
                    images = convert_from_bytes(
                        file_bytes,
                        first_page=page_index + 1,
                        last_page=page_index + 1,
                        dpi=300,
                    )
                    page_text = pytesseract.image_to_string(images[0])
                    text_parts.append(page_text.strip())
                except Exception as e:
                    print(f"OCR failed on page {page_index + 1} of '{filename}': {e}")
                    text_parts.append("")

        doc.close()

        full_text = "\n\n".join(part for part in text_parts if part)
        return {
            "text": full_text,
            "ocr_applied": ocr_applied,
            "page_count": page_count,
        }
