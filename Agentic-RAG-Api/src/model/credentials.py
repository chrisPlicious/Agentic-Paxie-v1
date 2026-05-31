#credentials.py
from pydantic import BaseModel
from typing import Optional

class AuthAICredentials(BaseModel):
    Provider : str
    ModelName: str
    Temperature : float
    ApiKey: str
    Endpoint : Optional[str] = None
    Version : Optional[str] = None
    ServiceProviderId : int
