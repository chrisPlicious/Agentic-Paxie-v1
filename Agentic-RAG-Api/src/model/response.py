from pydantic import BaseModel, Field

# this is a response format for the Agent
class ResponseModel(BaseModel):
    """Response from the LLM"""
    AIResponse: str = Field(description="The response from the LLM or AI message")
    InputToken: int = Field(description="Input token - Add all input tokens to this field")
    OutputToken: int = Field(description="Output token - Add all output tokens to this field")
    Source: str