import base64
import src.services_initialization as service
from src.model.document import DocumentModel
from src.model.credentials import AuthAICredentials
from src.services.document_converter import DocumentConverter
from src.services.verification_service import VerificationService


class IngestionPipeline:
    """
    Orchestrates the full document ingestion flow:
      fetch → convert (with OCR fallback) → LLM verification → embed or quarantine.

    Each stage is isolated: an error in one document does not affect others in
    the queue.
    """

    async def run(self, document_id: int) -> dict:
        """
        Runs the ingestion pipeline for a single document.

        Returns:
            {
                "status": "ok" | "quarantined" | "error",
                "conversion_method": str,
                "verification_status": str,
                "ocr_applied": bool,
                "reason": str | None
            }
        """
        filename = f"document_id={document_id}"
        conversion_method = "unknown"
        ocr_applied = False

        try:
            # --- 1. Fetch document from DB ---
            doc = service.dbAccess.sql_get_document_by_id(id=document_id)
            if not doc:
                raise ValueError(f"Document {document_id} not found in database.")

            filename = doc[1]          # FileName
            product_name = doc[2]      # ProductName
            doc_type = doc[4]          # DocumentType
            file_bytes: bytes = doc[5] # Data

            # --- 2. Convert (native extraction + OCR fallback) ---
            converter = DocumentConverter()
            converted = converter.convert(file_bytes, filename)

            ocr_applied = converted["ocr_applied"]
            conversion_method = converted["metadata"]["conversion_method"]
            page_count = converted["metadata"]["page_count"]
            text = converted["text"]

            # --- 3. LLM verification ---
            verification_service = _build_verification_service()
            verification = await verification_service.verify(text, filename)

            # --- 4a. Pass → embed into vector DB ---
            if verification.passed:
                document_model = DocumentModel(
                    id=document_id,
                    name=filename,
                    productName=product_name,
                    file=file_bytes,
                    doc_type=doc_type,
                )
                await service.embedder.add_document_with_text(
                    document=document_model,
                    text=text,
                    metadata={
                        **converted["metadata"],
                        "ocr_applied": ocr_applied,
                        "verification_status": "Passed",
                    },
                )
                service.dbAccess.sql_update_document_ingestion_status(
                    document_id=document_id,
                    status="Passed",
                    log=verification.reason,
                    ocr_applied=ocr_applied,
                    page_count=page_count,
                    conversion_method=conversion_method,
                )
                print(
                    f"[IngestionPipeline] '{filename}' PASSED verification "
                    f"(score={verification.score:.2f}, ocr={ocr_applied})."
                )
                return {
                    "status": "ok",
                    "conversion_method": conversion_method,
                    "verification_status": "Passed",
                    "ocr_applied": ocr_applied,
                    "reason": verification.reason,
                }

            # --- 4b. Fail → quarantine ---
            service.dbAccess.sql_update_document_ingestion_status(
                document_id=document_id,
                status="Quarantined",
                log=verification.reason,
                ocr_applied=ocr_applied,
                page_count=page_count,
                conversion_method=conversion_method,
            )
            print(
                f"[IngestionPipeline] '{filename}' QUARANTINED "
                f"(score={verification.score:.2f}). Reason: {verification.reason}"
            )
            return {
                "status": "quarantined",
                "conversion_method": conversion_method,
                "verification_status": "Quarantined",
                "ocr_applied": ocr_applied,
                "reason": verification.reason,
            }

        except Exception as e:
            print(f"[IngestionPipeline] ERROR processing '{filename}': {type(e).__name__}: {e}")
            return {
                "status": "error",
                "conversion_method": conversion_method,
                "verification_status": "Failed",
                "ocr_applied": ocr_applied,
                "reason": f"{type(e).__name__}: {e}",
            }


def _build_verification_service() -> VerificationService:
    """Builds VerificationService using the currently active answering model credentials."""
    db_row = service.dbAccess.sql_get_activated_answering_model()
    if not db_row:
        raise RuntimeError("No active answering model configured for verification.")

    credentials = AuthAICredentials(
        Provider=db_row[0],
        ModelName=db_row[1],
        Temperature=db_row[2],
        ApiKey=service.decryptor.cipher_func.decrypt(base64.b64decode(db_row[3])) if db_row[3] else None,
        Endpoint=service.decryptor.cipher_func.decrypt(base64.b64decode(db_row[4])) if db_row[4] else None,
        Version=db_row[5],
        ServiceProviderId=db_row[6],
    )
    return VerificationService(credentials)
