from langchain.agents import create_agent
from src.factory.ProviderFactory import AIProviderFactory
from src.model.credentials import AuthAICredentials
from src.model.response import ResponseModel
from src.agents.mcframega.mcframega_tools import SearchMCFrameGADocuments

class MCFrameGAAgent:
    def __init__(self, data: AuthAICredentials):
        self.model = data.ModelName
        self.providerId = data.ServiceProviderId
        try:
            llm_adapter = AIProviderFactory.create_llm(data)
        except ValueError:
            llm_adapter = None

        if llm_adapter is not None:
            self.llm = llm_adapter.get_llm()

        self.agent = create_agent(
            model=self.llm,
            tools=[SearchMCFrameGADocuments],
            system_prompt=""""""
            , response_format=ResponseModel
        )