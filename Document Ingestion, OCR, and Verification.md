# Task: Document Ingestion, OCR, and Verification

**Priority:** High
**Assigned To:** 
**Target Branch:** feature/document-ocr

## User Story
As a platform user, I want uploaded PDFs to be automatically processed — with OCR fallback for scanned documents, metadata generated on conversion, and LLM-generated questions used to verify quality — so that only properly converted documents are accepted into the vector database, reducing manual QA effort and improving retrieval accuracy.

## Background
The team reviewed document ingestion work — OCR fallback, metadata generation, and an automated verification step that generates realistic questions to validate converted documents before accepting them into the vector database — and flagged testing, data preparation, and cleansing as important, time-consuming activities that affect QA.

The team discussed PDF ingestion edge cases, OCR fallback for scanned PDFs, conversion to metadata, and the need to develop verification scripts that generate realistic questions via LLMs to determine if uploaded documents are properly converted before inclusion in the vector database.

The discussion opened with a focus on quality improvement through testing and the time required for those efforts. Speakers framed testing and data preparation as marketable value for the service. The team noted data preparation and cleansing as part of the offered service and confirmed plans to support those operations and design workflows accordingly.

## Out of Scope
- **Non-PDF file formats** — Ingestion of Word documents (.docx), spreadsheets, HTML pages, or other file types is not covered by this story. Only PDF files are in scope.
- **Manual document review UI** — Building a user-facing interface for reviewing quarantined or failed documents is not included. Failure handling is limited to logging and flagging in this iteration.
- **Vector database configuration or tuning** — Changes to the vector database schema, embedding model selection, or retrieval tuning are outside the scope of this story. The pipeline delivers accepted documents to the existing database.
- **LLM prompt optimisation for verification** — Fine-tuning or iterating on the verification prompt strategy is not part of this story. A baseline verification script is expected; prompt improvements are a separate workstream.
- **End-user document upload interface** — Front-end upload flows, progress indicators, or user notifications are not in scope. This story covers the backend ingestion pipeline only.
- **Multi-language OCR support** — OCR for non-English or multi-language documents is not a requirement for this story. Language detection and localised OCR handling are deferred to a future iteration.

## Acceptance Criteria

| # | Criteria |
|---|----------|
| 1 | **PDF ingestion & OCR fallback** — Given a PDF is uploaded to the system, when the system detects it is a scanned or image-based PDF, then it automatically applies OCR to extract text before proceeding with conversion, without requiring manual intervention. |
| 2 | **Metadata generation on conversion** — Given a PDF has been successfully parsed (natively or via OCR), when the document is converted, then structured metadata (e.g. title, source, page count, conversion method, timestamp) is automatically generated and attached to the document record. |
| 3 | **LLM-based verification via realistic questions** — Given a document has been converted and metadata generated, when the automated verification script runs, then the LLM generates a set of realistic, content-specific questions and validates that the converted document can answer them accurately, producing a pass/fail result. |
| 4 | **Conditional acceptance into vector database** — Given the verification step has completed, when the document passes the LLM verification threshold, then it is accepted and indexed into the vector database; if it fails, it is quarantined with a reason logged for review. |
| 5 | **Data preparation & cleansing as part of service** — Given a document requires cleansing before ingestion, when the ingestion workflow runs, then data preparation and cleansing steps are executed as defined in the workflow configuration, and the effort is tracked and attributable as a delivered service activity. |
| 6 | **Edge case handling & observability** — Given any step in the pipeline encounters an error (e.g. unreadable PDF, OCR failure, LLM timeout), when the failure occurs, then the system logs the error with context, halts ingestion for that document, and surfaces the issue for manual review — without affecting other documents in the queue. |

## Implementation Plan

1. **Add OCR dependencies to `Agentic-RAG-Api`** — Add `pytesseract`, `pdf2image`, and `PyMuPDF` (`fitz`) to `requirements.txt`. Install `tesseract-ocr` system package in the `Agentic-RAG-Api` Dockerfile (`apt-get install -y tesseract-ocr poppler-utils`). Update `docker-compose.yml` build accordingly.

2. **Create `src/services/ocr_service.py`** — New `OcrService` class that opens a PDF via `fitz`, checks if pages contain extractable text (character count threshold), and falls back to `pdf2image` + `pytesseract` for image-based pages.

3. **Create `src/services/document_converter.py`** — New `DocumentConverter` class that wraps native text extraction and calls `OcrService` on fallback. Returns extracted text plus structured metadata dict: `{ title, source, page_count, conversion_method, timestamp }`.

4. **Create `src/services/verification_service.py`** — New `VerificationService` class that uses `AIProviderFactory.create_llm()` (in `src/factory/ProviderFactory.py`) to generate realistic content-specific questions from the extracted text, then validates the document can answer them. Returns `VerificationResult(passed: bool, score: float, reason: str)`.

5. **Create `src/services/ingestion_pipeline.py`** — New `IngestionPipeline` class orchestrating the full flow: fetch document → convert (with OCR fallback) → generate metadata → run LLM verification → on pass, index via `EmbeddingService` (`src/embeddingService.py`); on fail, quarantine and log via `pgsql_db_access.py`.

6. **Update `POST /newDocument` in `main.py`** — Replace the existing direct embedding call with `IngestionPipeline.run(document_id)`. Return `{ status, conversion_method, verification_status, reason }` so the caller knows the outcome.

7. **Extend `Document` EF model in `EFModels/Document.cs`** — Add fields: `OcrApplied` (bool), `ConversionMethod` (string), `VerificationStatus` (string: `Pending` / `Passed` / `Failed` / `Quarantined`), `VerificationLog` (string), `PageCount` (int).

8. **Add EF Core migration** — Run `dotnet ef migrations add AddDocumentIngestionFields` in `ASP.NET-Proof-of-Concept/NPaxAIChatAssistant.Api/`, then `dotnet ef database update`. Update `DocumentRequest` DTO in `Dtos/` to expose new fields.

9. **Update `DocumentsController.cs` `AddDocument`** — After persisting the record, fire `POST /ai/newDocument` (proxied via nginx to `python-ai`). Handle failure responses from the AI service and update `VerificationStatus` on the `Document` record accordingly.

10. **Extend embedding observability** — Capture `OcrApplied`, `ConversionMethod`, and `VerificationStatus` in the `EmbeddingLogs` table (Python `src/model/embedding_log.py` + ASP.NET `EFModels/EmbeddingLogs.cs`) so results surface in the existing `LoggingController.cs` → `GET /api/logging/embeddingLogs`.

11. **Add standalone verification script** — Create `scripts/verify_document.py` as a CLI tool for manual verification runs and QA testing outside the pipeline.

## Rollback Plan

1. **Disable via feature flag (immediate, zero-downtime)** — Toggle the `document-ocr-pipeline` feature flag off via `PUT /api/featureflags/{id}/toggle` (`FeatureFlagsController.cs`). The `POST /newDocument` route in `main.py` should gate the new pipeline on this flag (checked via `feature_flag_service.py`), reverting to the previous direct-embedding behaviour without a redeploy.

2. **Redeploy previous Docker images** — If a code rollback is needed, revert the `feature/document-ocr` branch changes and rebuild: `docker compose down && docker compose up -d --build`. This restores the previous `python-ai` and `backend` containers.

3. **Revert the EF Core database migration** — Run `dotnet ef database update <previous-migration-name>` inside the `backend` container (or locally against the dev DB) to drop the added columns (`OcrApplied`, `ConversionMethod`, `VerificationStatus`, `VerificationLog`, `PageCount`) from the `Documents` and `EmbeddingLogs` tables.

4. **Remove OCR system packages (if needed)** — If the Dockerfile was rebuilt with `tesseract-ocr` and `poppler-utils`, revert the `Agentic-RAG-Api` Dockerfile to the prior version and rebuild the `python-ai` container.

5. **Verify rollback** — Confirm document upload and embedding flow via `POST /api/documents` → `POST /ai/newDocument` works end-to-end. Check `GET /api/logging/embeddingLogs` to confirm logs are recording normally.

**Rollback Time:** 10 minutes
