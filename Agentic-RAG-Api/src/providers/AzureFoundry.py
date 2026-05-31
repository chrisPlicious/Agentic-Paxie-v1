from src.abstract.ServiceAdapter import IServiceAIProvider
from src.model.credentials import AuthAICredentials
from langchain_openai import AzureChatOpenAI
class AzureFoundryAdapter(IServiceAIProvider):
    # This model is the gateway for multiple models. Why? Azure unified platform does not work
    # Different models and providers work through this foundry api
    def __init__(self, data: AuthAICredentials ):
        self.llm = AzureChatOpenAI(
            model=data.ModelName,
            azure_endpoint=data.Endpoint,
            api_key=data.ApiKey,
            api_version=data.Version,
            temperature=data.Temperature,
            max_retries=1,
            timeout=60,
        )

        sub = data.ModelName[:7]
        if sub.lower() == 'mistral':
            print('mistral-initialized')
            self.llm = self.llm.bind(tool_choice='auto')


    def get_llm(self):
        return self.llm

