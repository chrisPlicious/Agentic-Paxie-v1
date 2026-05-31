from src.abstract.ServiceAdapter import IServiceAIProvider
from langchain_mistralai import ChatMistralAI
from src.model.credentials import AuthAICredentials
from langchain_mistralai import ChatMistralAI

class MistralAdapter(IServiceAIProvider):
    def __init__(self, data: AuthAICredentials):
        self.llm = ChatMistralAI(
            model=data.ModelName,
            api_key=data.ApiKey,
            temperature=data.Temperature,
            max_retries=1,
            timeout=60
            
        )

    def get_llm(self):
        return self.llm