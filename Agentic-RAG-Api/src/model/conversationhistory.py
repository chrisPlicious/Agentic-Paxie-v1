from pydantic import BaseModel
from datetime import datetime

# this class is used for logging model
class ConversationHistory(BaseModel):
    user_id : str
    session_id : str
    user_message : str
    session_title : str
    ai_response : str
    timestamp : datetime