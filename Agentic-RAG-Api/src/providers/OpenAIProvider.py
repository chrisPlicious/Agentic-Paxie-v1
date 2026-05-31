from src.abstract.ServiceAdapter import IServiceAIProvider
from langchain_openai import ChatOpenAI
from src.model.credentials import AuthAICredentials

class OpenAIAdapter(IServiceAIProvider):
    def __init__(self, data: AuthAICredentials ):
            self.llm = ChatOpenAI(
                api_key=data.ApiKey,
                model=data.ModelName,
                max_retries=1,
                timeout=60,
                temperature=data.Temperature,
            )
    def get_llm(self):
        return self.llm

