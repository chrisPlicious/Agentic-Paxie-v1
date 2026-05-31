from pydantic import BaseModel
from datetime import datetime

# this class is used to log embeddings
class EmbeddingLog(BaseModel):
    ProductName : str
    DocumentName : str
    EmbeddingModel : str
    LLMModel : str
    TextTokenCount: float
    ImageTextTokenInput : float
    ImageTextTokenOutput : float
    TimeStamp: datetime
    EmbeddingProviderId : int
    LLMProviderId : int
    OcrApplied: bool = False
    ConversionMethod: str = "native"
    VerificationStatus: str = "Pending"
