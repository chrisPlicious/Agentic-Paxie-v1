"""
verify_document.py — Manual document verification CLI.

Runs the OCR extraction + LLM verification pipeline against a single document
without indexing it into the vector DB. Useful for QA testing and debugging
outside the ingestion pipeline.

Usage (from the repo root):
    python scripts/verify_document.py --document-id 42
    python scripts/verify_document.py --document-id 42 --verbose

Requires the Python AI service environment (Agentic-RAG-Api/.env) to be loaded.
"""

import asyncio
import sys
import os

# Allow imports from the Agentic-RAG-Api source tree
_SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
_API_DIR = os.path.join(_SCRIPT_DIR, "..", "Agentic-RAG-Api")
sys.path.insert(0, _API_DIR)

import typer
from dotenv import load_dotenv

load_dotenv(os.path.join(_API_DIR, ".env"))

app = typer.Typer(help="Manual document verification outside the ingestion pipeline.")


@app.command()
def verify(
    document_id: int = typer.Option(..., "--document-id", "-d", help="DB DocumentId to verify."),
    verbose: bool = typer.Option(False, "--verbose", "-v", help="Print extracted text excerpt."),
):
    """
    Fetch a document by ID, run OCR extraction and LLM verification, and report
    pass/fail without writing anything to the vector DB.
    """
    asyncio.run(_run(document_id, verbose))


async def _run(document_id: int, verbose: bool):
    import base64

    import src.services_initialization as service
    from src.services.document_converter import DocumentConverter
    from src.services.verification_service import VerificationService
    from src.model.credentials import AuthAICredentials

    typer.echo(f"\n[verify_document] Fetching document id={document_id} ...")

    doc = service.dbAccess.sql_get_document_by_id(id=document_id)
    if not doc:
        typer.echo(f"[ERROR] Document {document_id} not found.", err=True)
        raise typer.Exit(code=1)

    filename: str = doc[1]
    file_bytes: bytes = doc[5]

    typer.echo(f"[verify_document] File: {filename}")
    typer.echo(f"[verify_document] Running OCR + conversion ...")

    converter = DocumentConverter()
    try:
        converted = converter.convert(file_bytes, filename)
    except ValueError as e:
        typer.echo(f"[ERROR] {e}", err=True)
        raise typer.Exit(code=1)

    text: str = converted["text"]
    meta = converted["metadata"]

    typer.echo(f"[verify_document] Conversion method : {meta['conversion_method']}")
    typer.echo(f"[verify_document] OCR applied       : {converted['ocr_applied']}")
    typer.echo(f"[verify_document] Page count        : {meta['page_count']}")
    typer.echo(f"[verify_document] Extracted chars   : {len(text)}")

    if verbose:
        typer.echo("\n--- Text excerpt (first 800 chars) ---")
        typer.echo(text[:800])
        typer.echo("--- End excerpt ---\n")

    typer.echo(f"[verify_document] Running LLM verification ...")

    db_row = service.dbAccess.sql_get_activated_answering_model()
    if not db_row:
        typer.echo("[ERROR] No active answering model configured.", err=True)
        raise typer.Exit(code=1)

    credentials = AuthAICredentials(
        Provider=db_row[0],
        ModelName=db_row[1],
        Temperature=db_row[2],
        ApiKey=service.decryptor.cipher_func.decrypt(base64.b64decode(db_row[3])) if db_row[3] else None,
        Endpoint=service.decryptor.cipher_func.decrypt(base64.b64decode(db_row[4])) if db_row[4] else None,
        Version=db_row[5],
        ServiceProviderId=db_row[6],
    )

    verifier = VerificationService(credentials)
    result = await verifier.verify(text, filename)

    status = typer.style("PASSED", fg=typer.colors.GREEN, bold=True) if result.passed else typer.style("FAILED", fg=typer.colors.RED, bold=True)
    typer.echo(f"\n[verify_document] Result : {status}")
    typer.echo(f"[verify_document] Score  : {result.score:.2f}")
    typer.echo(f"[verify_document] Reason : {result.reason}")

    raise typer.Exit(code=0 if result.passed else 1)


if __name__ == "__main__":
    app()
