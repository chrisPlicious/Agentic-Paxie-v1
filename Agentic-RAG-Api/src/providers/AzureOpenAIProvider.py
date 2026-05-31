from src.abstract.ServiceAdapter import IServiceAIProvider
from langchain_openai import AzureChatOpenAI
from src.model.credentials import AuthAICredentials

class AzureOpenAIAdapter(IServiceAIProvider):
    def __init__(self, data: AuthAICredentials ):
            self.llm = AzureChatOpenAI(
                model=data.ModelName,
                api_version=data.Version,
                azure_endpoint=data.Endpoint,
                api_key=data.ApiKey,
                temperature =data.Temperature,
                max_retries=1,
                streaming=True,
                timeout=60,
            )

    def get_llm(self):
        return self.llm

