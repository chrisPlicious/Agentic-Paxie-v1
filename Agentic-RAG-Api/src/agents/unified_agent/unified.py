#unified.py
import json
from src.model.credentials import AuthAICredentials
from src.factory.ProviderFactory import AIProviderFactory
from langchain.agents import create_agent
from src.model.response import ResponseModel
from src.agents.unified_agent.unified_tools import search_dr_sum, search_mcframe_7, search_mcframe_ga ,search_motion_board
from typing import TypedDict, Annotated
import operator
from langchain_core.messages import AnyMessage
from langgraph.graph import StateGraph, START, END
from langchain_core.prompts import ChatPromptTemplate
from src.model.response import ResponseModel
from src.agentTools import search_company_management, search_company_policy, search_company_profile, search_product_service, get_active_job_postings

from src.services.feature_flag_service import is_websearch_enabled

from langchain_tavily import TavilySearch
import os
import src.services_initialization as service

# AgentType enum values
AGENT_TYPE_QUERY_IDENTIFIER = "QueryIdentifier"
AGENT_TYPE_ANSWERING = "Answering"
AGENT_TYPE_REFLECTION = "Reflection"

class ReflectionState(TypedDict):
    NodeStage: str
    Context: str
    WorkflowResponses: Annotated[list[AnyMessage], operator.add]
    ReflectedResponse: Annotated[list[AnyMessage], operator.add]
    Query: Annotated[list[AnyMessage], operator.add]
    StructuredOutput : ResponseModel
    WillContinue : str
    FinalAnswer: str
    Source: str

class UnifiedAgent:
    def __init__(self, data : AuthAICredentials):
        self.model = data.ModelName
        self.providerId = data.ServiceProviderId
        self.provider = data.Provider
        try:
            llm_adapter = AIProviderFactory.create_llm(data)
        except ValueError:
            llm_adapter = None

        if llm_adapter is not None:
            print('RAG Initialized')
            self.llm = llm_adapter.get_llm()

        # answering prompt
        prompts = service.system_prompts
        answering_prompt = prompts.get(AGENT_TYPE_ANSWERING)
        
        self.agent = create_agent(
            model=self.llm,
            tools=[search_dr_sum, search_mcframe_ga, search_mcframe_7, search_motion_board,
                    search_company_management, search_company_policy, search_company_profile, search_product_service, get_active_job_postings],
            system_prompt=answering_prompt
            , response_format=ResponseModel
        )
        self.reflection_llm = None
        self.reflection_model = None
        self.reflection_id = None
        
    def set_reflection_llm(self, credentials: AuthAICredentials):
        self.reflection_model = credentials.ModelName
        self.reflection_id = credentials.ServiceProviderId
        self.reflection_llm = AIProviderFactory.create_llm(credentials).get_llm()

    def compileGraph(self):
        workflow = StateGraph(ReflectionState)
        workflow.add_node("answer_agent", self.AnsweringAgent)
        workflow.add_node("reflection_agent", self.ReflectionAgent)
        workflow.add_node("identifier", self.QueryIdentifierAgent)
        workflow.add_node("websearch_agent", self.WebSearchAgent)
        workflow.add_edge(START, "identifier")
        workflow.add_conditional_edges('identifier', self.CheckAnswer, {'YES' : 'answer_agent', 'NO': END})
        workflow.add_conditional_edges(
            "answer_agent",
            self.RouteAfterAnswer,
            {
                "websearch": "websearch_agent",
                "continue": "reflection_agent",
                "end": END
            }
        )
        workflow.add_edge("reflection_agent", END)
        workflow.add_edge("websearch_agent", "reflection_agent")
        return workflow.compile()

        
    async def AnsweringAgent(self, state: ReflectionState):
        response = await self.agent.ainvoke( {
            "messages": state["Query"],
        }) 
        print('Answer Agent Finished')

        if response['structured_response'].AIResponse == 'INSUFFICIENT INFORMATION':
            return {
                "NodeStage": "Empty_DB",
                "WillContinue": "WEBSEARCH",
                "WorkflowResponses": response['messages'],
                "Query": state["Query"],
                "StructuredOutput": ResponseModel(
                    AIResponse='INSUFFICIENT INFORMATION',
                    InputToken=0,
                    OutputToken=0,
                    Source="Product"
                )
            }

        return {
            "WillContinue": 'continue',
            "WorkflowResponses": response['messages'],
            "StructuredOutput": ResponseModel(
                AIResponse=response['structured_response'].AIResponse,
                InputToken=response['structured_response'].InputToken,
                OutputToken=response['structured_response'].OutputToken,
                Source="product"
            )
        }
    
    def RouteAfterAnswer(self, state: ReflectionState):
        if state["WillContinue"] == "WEBSEARCH":
            if not is_websearch_enabled():
                print("WebSearch disabled by feature flag")
                return "continue"

            return "websearch"

        if state["WillContinue"] == "INSUFFICIENT INFORMATION":
            return "end"

        return "continue"
    
    async def QueryIdentifierAgent(self, state: ReflectionState):
        prompts = service.system_prompts
        identifier_prompt = prompts.get(AGENT_TYPE_QUERY_IDENTIFIER)
        template = ChatPromptTemplate.from_messages([
            ("system", identifier_prompt),
            ("human", "User query: {query}")
        ])

        identifier = template | self.llm  
        response = identifier.invoke({
            "query": state["Query"]
        })
        return {
            "NodeStage" : "Rejected_Query",
            "WorkflowResponses": [response],
            "FinalAnswer" : response.content
        }

    def CheckAnswer(self, state: ReflectionState):
        if state["FinalAnswer"].strip().upper() == 'YES':
            return "YES"
        else:
            return 'NO'

    async def ReflectionAgent(self, state: ReflectionState):
        if self.reflection_llm is None:
            raise RuntimeError("Reflection LLM not set. Call set_reflection_llm() before invoking the graph.")

        prompts = service.system_prompts
        reflection_prompt = prompts.get(AGENT_TYPE_REFLECTION)

        # Build a lookup map of ALL candidate references from tool responses.
        # Keys are filenames so we can quickly filter after the LLM declares
        # which sources it actually used.
        candidate_refs = {}
        for msg in state["WorkflowResponses"]:
            if hasattr(msg, 'content') and isinstance(msg.content, str):
                try:
                    if '{' in msg.content and '}' in msg.content:
                        json_str = msg.content[msg.content.find('{'):msg.content.rfind('}')+1]
                        data = json.loads(json_str)
                        if isinstance(data, dict) and 'results' in data:
                            for result in data['results']:
                                if not isinstance(result, dict):
                                    continue
                                filename = result.get('document_filename', result.get('filename', 'Document'))
                                is_sensitive = result.get('is_sensitive', False)
                                url = result.get('download_url')
                                if filename and filename not in candidate_refs:
                                    candidate_refs[filename] = {
                                        'url': url,
                                        'is_sensitive': is_sensitive
                                    }
                except Exception:
                    pass

        # Ask the reflection LLM to declare only the sources it actually used.
        # We append the instruction to the ai_answer input so the reflection
        # system prompt is not modified.
        ai_answer_input = state['StructuredOutput'].AIResponse
        if candidate_refs:
            filenames_list = list(candidate_refs.keys())
            ai_answer_input += (
                f"\n\nAvailable retrieved source documents: {filenames_list}\n"
                "After your refined response, on a NEW LINE write exactly:\n"
                "USED_SOURCES: <comma-separated filenames you drew from, or 'none'>"
            )

        template = ChatPromptTemplate.from_messages([
            ("system", reflection_prompt),
            ("user", "Tool Responses: {ai_responses}"),
            ("user", "AI Answer: {ai_answer}")
        ])

        reflection = template | self.reflection_llm
        response = await reflection.ainvoke({
            "ai_responses": state["WorkflowResponses"],
            'ai_answer': ai_answer_input
        })

        # Parse USED_SOURCES to build a filtered reference list containing
        # only documents the reflection LLM says it drew from.
        final_answer = response.content
        references = []
        if candidate_refs and 'USED_SOURCES:' in final_answer:
            parts = final_answer.split('USED_SOURCES:', 1)
            final_answer = parts[0].strip()
            used_str = parts[1].strip()
            if used_str.lower() != 'none' and used_str:
                for raw_name in used_str.split(','):
                    fname = raw_name.strip()
                    if fname in candidate_refs:
                        ref = candidate_refs[fname]
                        references.append({
                            'filename': fname,
                            'url': ref['url'],
                            'is_sensitive': ref['is_sensitive']
                        })

        # Append [From the Internet] if the source is web
        if state['StructuredOutput'].Source == "web":
            final_answer = f"[From the Internet] {final_answer}"

        # Add references section if we have any
        if references:
            final_answer += "\n\n**References:**\n"
            for ref in references:
                if ref.get('is_sensitive'):
                    final_answer += f"- {ref['filename']} — *Sorry, this file contains sensitive information.*\n"
                else:
                    final_answer += f"- [{ref['filename']}]({ref['url']})\n"

        return {
            "NodeStage": "Reflected",
            "ReflectedResponse": [response],
            "FinalAnswer": final_answer,
            "Source": state['StructuredOutput'].Source,
            "References": references
        }

    async def WebSearchAgent(self, state: ReflectionState):
        print("Web search fallback triggered")

        raw_query = state["Query"][-1].content
        if "Query:" in raw_query:
            raw_query = raw_query.split("Query:")[-1].strip()

        search_tool = TavilySearch(
            tavily_api_key=os.getenv("TAVILY_API_KEY"),
            max_results=5
        )
        results = await search_tool.ainvoke(raw_query)

        if isinstance(results, dict) and "results" in results:
            results = results["results"]

        web_context = "\n".join(
            r.get("content", "")
            for r in results
            if isinstance(r, dict)
        )

        prompt = ChatPromptTemplate.from_messages([
            ("system", """
            You are answering using external web search results.
            Use ONLY the provided web search content.
            Do not invent information.
            If the web results are not related to N-PAX or its products,
            respond exactly: INSUFFICIENT INFORMATION
            """),
            ("user", "User Question: {question}"),
            ("user", "Web Results: {context}")
        ])

        chain = prompt | self.llm

        response = await chain.ainvoke({
            "question": raw_query,
            "context": web_context
        })

        if not web_context.strip():
            return {
                "NodeStage": "WebSearch",
                "WillContinue": "continue",
                "WorkflowResponses": state["WorkflowResponses"] + [response],
                "StructuredOutput": ResponseModel(
                    AIResponse='INSUFFICIENT INFORMATION',
                    InputToken=0,
                    OutputToken=0,
                    Source="web"
                ),
            }

        # Otherwise, use LLM to answer using web data
        prompt = ChatPromptTemplate.from_messages([
            ("system", """
            You are answering using external web search results.
            Use ONLY the provided web search content.
            Do not invent information.
            """),
            ("user", "User Question: {question}"),
            ("user", "Web Results: {context}")
        ])

        chain = prompt | self.llm

        response = await chain.ainvoke({
            "question": state["Query"][-1].content,
            "context": web_context
        })

        return {
            "NodeStage": "WebSearch",
            "WillContinue": "continue",
            "WorkflowResponses": state["WorkflowResponses"] + [response],
            "StructuredOutput": ResponseModel(
                AIResponse=response.content,
                InputToken=0,
                OutputToken=0,
                Source="web"  # flag as web-sourced
            ),
        }