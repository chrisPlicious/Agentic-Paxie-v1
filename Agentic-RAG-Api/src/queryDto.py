from pydantic import BaseModel
from typing import Optional

class query_dto(BaseModel):
    query : str
    context: Optional[str] = ''
    id : str
    user_id: Optional[str] = 'guest'
    save_history: bool = True

