from src.abstract.ServiceAdapter import IServiceAIProvider
from langchain_anthropic import ChatAnthropic
from src.model.credentials import AuthAICredentials

class AnthropicAdapter(IServiceAIProvider):
    def __init__(self, data: AuthAICredentials):
        self.llm = ChatAnthropic(
            api_key=data.ApiKey,
            model_name=data.ModelName,
            max_retries=1,
            timeout=60,
            temperature=data.Temperature
        )

        
    def get_llm(self):
        return self.llm