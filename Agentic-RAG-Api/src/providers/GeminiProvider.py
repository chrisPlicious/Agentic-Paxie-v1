from src.abstract.ServiceAdapter import IServiceAIProvider
from src.model.credentials import AuthAICredentials
from langchain_google_genai import ChatGoogleGenerativeAI

class GeminiAdapter(IServiceAIProvider):
    def __init__(self, data : AuthAICredentials):
        self.llm = ChatGoogleGenerativeAI(
            model=data.ModelName,
            google_api_key=data.ApiKey,
            max_retries=1,
            temperature=data.Temperature,
            timeout=60,
        
        )

    def get_llm(self):
        return self.llm