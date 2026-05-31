from src.abstract.ServiceAdapter import IServiceAIProvider
from src.providers.OpenAIProvider import OpenAIAdapter
from src.providers.GeminiProvider import GeminiAdapter
from src.providers.AnthropicProvider import AnthropicAdapter
from src.providers.MistralProvider import MistralAdapter
from src.providers.AzureFoundry import AzureFoundryAdapter
from src.model.credentials import AuthAICredentials

class AIProviderFactory: 
    @staticmethod
    def create_llm(data: AuthAICredentials) -> IServiceAIProvider: 
        if data.Provider == "OpenAI":
            return OpenAIAdapter(data)
        elif data.Provider == 'AzureAIFoundry':
            return AzureFoundryAdapter(data=data)
        elif data.Provider == "Gemini":
            return GeminiAdapter(data)
        elif data.Provider == "Mistral":
            return MistralAdapter(data)
        elif data.Provider == "Anthropic":
            return AnthropicAdapter(data)
        else:
            raise ValueError(f"{data.Provider} not found...")