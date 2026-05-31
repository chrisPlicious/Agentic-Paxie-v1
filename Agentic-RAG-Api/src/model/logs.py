from pydantic import BaseModel
from datetime import datetime
from typing import Optional

# this class is used for logging model
class LogModel(BaseModel):
    UserQuery: str
    AIResponse : str
    AnsweringModel : str
    ReflectionModel : str
    NodeStage : str
    AnsweringTotalInputToken : float
    AnsweringTotalOutputToken : float
    ReflectionTotalInputToken : float
    ReflectionTotalOutputToken : float
    TotalProcessingTime : float
    AnsweringTotalToolCalls : float
    TimeStamp : datetime
    ServiceProviderId : int
    ReflectionProviderId : int
    IsWebSearch: bool
    UserId: Optional[str] = None

