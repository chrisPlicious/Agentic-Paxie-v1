from pydantic import BaseModel
from typing import Optional

class DocumentModel(BaseModel):
    id: int
    file: bytes
    doc_type: Optional[str] = None
    name: str
    productName : str