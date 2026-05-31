#agent.py
from src.model.credentials import AuthAICredentials
from langchain.agents import create_agent
from src.agentTools import get_active_job_postings, search_company_management, search_company_policy, search_company_profile, search_product_service
from src.factory.ProviderFactory import AIProviderFactory
from src.model.response import ResponseModel

class Agent:
    # this definition constructor - instantiates an agent with tools
    # deprecated code - previous implementation
    def __init__(self, data : AuthAICredentials):
        self.model = data.ModelName
        self.providerId = data.ServiceProviderId
        try:
            llm_adapter = AIProviderFactory.create_llm(data)
        except ValueError:
            llm_adapter = None

        if llm_adapter is not None:
            print('RAG Initialized')
            self.llm = llm_adapter.get_llm()

        self.agent = create_agent(
            model=self.llm,
            tools=[get_active_job_postings, search_product_service, search_company_profile, search_company_management, search_company_policy],
            system_prompt="""You are the N-PAX Cebu Corporation Assistant. Answer questions about N-PAX's profile, management, products, policies, and job postings.
            GUIDELINES:
            - Call a tool ONLY ONCE
            - Call a tool ONLY when you need to retrieve factual information you don't already have.
            - Once you have the information from a tool, use that to answer the question directly.
            - Only answer N-PAX-related questions; politely decline others.
            - Be concise and factual.
            - Never invent information.
            - You can assess a resume/cv if the query contains a resume or cv.
            - Do not summarize documents.
            - Use only one tool per query—choose the most relevant one.
            When answering, search relevant documents using the appropriate tool."""
            , response_format=ResponseModel)

    
