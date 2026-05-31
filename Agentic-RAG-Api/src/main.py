import sys
import asyncio
import time

from src.factory.ProviderFactory import AIProviderFactory
if sys.platform == 'win32':
    asyncio.set_event_loop_policy(asyncio.WindowsSelectorEventLoopPolicy())
from fastapi import FastAPI, Depends, HTTPException
from src.agent import Agent
from fastapi.middleware.cors import CORSMiddleware
from langchain_core.messages import HumanMessage, AIMessage
import uvicorn
from src.queryDto import query_dto
from src.model.logs import LogModel
from src.model.conversationhistory import ConversationHistory
from src.utilities.logging_helper import calculate_total_tokens
from src.model.model_service_dto import ModelServiceDto
from src.model.credentials import AuthAICredentials
import base64
from src.model.document import DocumentModel
from src.services.ingestion_pipeline import IngestionPipeline
import src.services_initialization as service
from src.agents.unified_agent.unified import UnifiedAgent
from datetime import datetime

from pydantic import BaseModel
from sqlalchemy import create_engine, Column, Integer, String, Text, DateTime, func
from sqlalchemy.ext.declarative import declarative_base
from sqlalchemy.orm import sessionmaker, Session
import json
from fastapi.responses import StreamingResponse

# Database Configuration (TO BE CONTINUED)
DATABASE_URL = "postgresql+psycopg://langchain:langchain@postgres:5432/NpaxChatAssistant"
engine = create_engine(DATABASE_URL)
SessionLocal = sessionmaker(autocommit=False, autoflush=False, bind=engine)
Base = declarative_base()

# Database Model
class ConversationChatHistory(Base):
    __tablename__ = "ConversationHistories"
    id = Column(Integer, primary_key=True, index=True)
    user_id = Column(String, index=True)
    session_id = Column(String, index=True)
    session_title = Column(String)
    user_message = Column(Text)
    ai_response = Column(Text)
    timestamp = Column(DateTime, default=datetime.now())

app = FastAPI()

list_origins = [ "http://localhost:5173",
                "http://localhost:5174",
                "https://ai.n-pax.com",
                "https://www.n-pax.com"]
app.add_middleware(
    CORSMiddleware,
    allow_origins = list_origins,
    allow_credentials = True,
    allow_methods = ["*"],
    allow_headers = ["*"]
)

def get_db():
    db = SessionLocal()
    try:
        yield db
    finally:
        db.close()
# database 
# decryptor
answeringAgent = None  # UnifiedAgent — handles the full graph
reflectionAgent = None  # AuthAICredentials — just the reflection LLM credentials

# startup — answering
try:
    db_answering = service.dbAccess.sql_get_activated_answering_model()
    if db_answering:
        answeringAgent = UnifiedAgent(AuthAICredentials(
            Provider=db_answering[0],
            ModelName=db_answering[1],
            Temperature=db_answering[2],
            ApiKey=service.decryptor.cipher_func.decrypt(base64.b64decode(db_answering[3])) if db_answering[3] else None,
            Endpoint=service.decryptor.cipher_func.decrypt(base64.b64decode(db_answering[4])) if db_answering[4] else None,
            Version=db_answering[5],
            ServiceProviderId=db_answering[6]
        ))
except Exception as error:
    print("No answering model initialized:", error)

# startup — reflection
try:
    db_reflection = service.dbAccess.sql_get_activated_reflection_model()
    if db_reflection:
        reflectionAgent = AuthAICredentials(
            Provider=db_reflection[0],
            ModelName=db_reflection[1],
            Temperature=db_reflection[2],
            ApiKey=service.decryptor.cipher_func.decrypt(base64.b64decode(db_reflection[3])) if db_reflection[3] else None,
            Endpoint=service.decryptor.cipher_func.decrypt(base64.b64decode(db_reflection[4])) if db_reflection[4] else None,
            Version=db_reflection[5],
            ServiceProviderId=db_reflection[6]
        )
        # inject into answering agent if both loaded
        if answeringAgent and reflectionAgent:
            answeringAgent.set_reflection_llm(reflectionAgent)
except Exception as error:
    print("No reflection model initialized:", error)


chat_session = {}

# this endpoint acts the switch for switching ai models
# this switch answering models only
@app.put("/SwitchModel")
async def switch_answering_model(data: ModelServiceDto) -> str:
    global answeringAgent, reflectionAgent
    try:
        db_data = service.dbAccess.sql_get_model(data.id)
        credentials = AuthAICredentials(
            Provider=db_data[0], ModelName=db_data[1], Temperature=db_data[2],
            ApiKey=service.decryptor.cipher_func.decrypt(base64.b64decode(db_data[3])) if db_data[3] else None,
            Endpoint=service.decryptor.cipher_func.decrypt(base64.b64decode(db_data[4])) if db_data[4] else None,
            Version=db_data[5], ServiceProviderId=db_data[6]
        )
        agent = UnifiedAgent(credentials)
        await agent.llm.ainvoke([HumanMessage(content='test')])
        # re-inject current reflection into new answering agent
        if reflectionAgent:
            agent.set_reflection_llm(reflectionAgent)
        answeringAgent = agent
        return "Success"
    except Exception as err:
        raise HTTPException(status_code=400, detail=f"{err}")


@app.put("/switch-reflectionModel")
async def switch_reflection_model(data: ModelServiceDto) -> str:
    global answeringAgent, reflectionAgent
    try:
        db_data = service.dbAccess.sql_get_model(data.id)
        credentials = AuthAICredentials(
            Provider=db_data[0], ModelName=db_data[1], Temperature=db_data[2],
            ApiKey=service.decryptor.cipher_func.decrypt(base64.b64decode(db_data[3])) if db_data[3] else None,
            Endpoint=service.decryptor.cipher_func.decrypt(base64.b64decode(db_data[4])) if db_data[4] else None,
            Version=db_data[5], ServiceProviderId=db_data[6]
        )
        test_llm = AIProviderFactory.create_llm(credentials).get_llm()
        await test_llm.ainvoke([HumanMessage(content='test')])
        reflectionAgent = credentials
        # inject updated reflection into current answering agent
        if answeringAgent:
            answeringAgent.set_reflection_llm(reflectionAgent)
        return "Success"
    except Exception as err:
        raise HTTPException(status_code=400, detail=f"{err}")

@app.get("/")
async def root():
    return {"Hello" : "World"}


class TokenCountRequest(BaseModel):
    text: str
    model: str = "gpt-5-mini"

@app.post("/count-tokens")
async def count_tokens(req: TokenCountRequest):
    import tiktoken

    # Normalize: lowercase, strip _FG1/_FG2 credential suffixes
    model_lower = req.model.strip().lower()
    if "_fg" in model_lower:
        model_lower = model_lower[: model_lower.rfind("_fg")]

    # GPT-4o / GPT-5 family uses o200k_base; everything else falls back to cl100k_base
    encoding_name = "o200k_base" if "gpt" in model_lower else "cl100k_base"

    try:
        enc = tiktoken.get_encoding(encoding_name)
        token_count = len(enc.encode(req.text))
        return {"tokens": token_count, "encoding": encoding_name}
    except Exception:
        # Fallback so the frontend always gets a number
        return {"tokens": max(1, len(req.text) // 4), "encoding": "approximate"}


@app.post("/tokenize")
async def tokenize(req: TokenCountRequest):
    import tiktoken

    model_lower = req.model.strip().lower()
    if "_fg" in model_lower:
        model_lower = model_lower[: model_lower.rfind("_fg")]

    encoding_name = "o200k_base" if "gpt" in model_lower else "cl100k_base"

    try:
        enc = tiktoken.get_encoding(encoding_name)
        token_ids = enc.encode(req.text)
        tokens = [
            {"text": enc.decode_single_token_bytes(tid).decode("utf-8", errors="replace"), "id": tid}
            for tid in token_ids
        ]
        return {"tokens": tokens, "encoding": encoding_name}
    except Exception:
        return {"tokens": [], "encoding": "error"}


# this endpoint is used to add new documents to the vector database
@app.post("/newDocument")
async def ingest_new_document(id: int) -> dict:
    try:
        if service.dbAccess.sql_get_feature_flag("document-ocr-pipeline"):
            # New pipeline: OCR fallback → metadata → LLM verification → conditional indexing
            result = await IngestionPipeline().run(document_id=id)
            return result
        else:
            # Legacy path: direct embedding with no verification
            document = service.dbAccess.sql_get_document_by_id(id=id)
            await service.embedder.add_document(DocumentModel(
                id=document[0],          # DocumentId
                name=document[1],        # FileName
                productName=document[2], # ProductName
                file=document[5],        # Data
                doc_type=document[4],    # DocumentType
            ))
            return {
                "status": "ok",
                "conversion_method": "native",
                "verification_status": "Bypassed",
                "ocr_applied": False,
                "reason": None,
            }
    except Exception as e:
        print(f"[/newDocument] Unhandled error for id={id}: {e}")
        return {
            "status": "error",
            "conversion_method": "unknown",
            "verification_status": "Failed",
            "ocr_applied": False,
            "reason": str(e),
        }

# this endpoint serves as the chatbot ai 
@app.post("/chatbot-ai")
async def chatbot_ai(query_request: query_dto, db: Session = Depends(get_db)) -> dict:
    global chat_session
    try:
        if answeringAgent is None:
            raise HTTPException(status_code=503, detail="Answering model is not initialized.")
        if answeringAgent.reflection_llm is None:
            raise HTTPException(status_code=503, detail="Reflection model is not initialized.")

        print(f"Query Chatbot context: {query_request.context}")
        session = chat_session.get(query_request.id, [])
        messages = []
        for msg in session:
            if msg["role"] == "human":
                messages.append(HumanMessage(content=msg["content"]))
            elif msg["role"] == "assistant":
                messages.append(AIMessage(content=msg["content"]))
        messages.append(HumanMessage(content=f"FOCUS TOPIC: {query_request.context} Query: {query_request.query}" if query_request.context else query_request.query))
        
        graph = answeringAgent.compileGraph()  # agenticRag → answeringAgent
        start = time.time()
        response = await graph.ainvoke({
            "Query": messages,
            "Context": query_request.context
        })

        is_web = response["FinalAnswer"].startswith("[From the Internet]")
        end = time.time()

        session.append({"role": "human", "content": query_request.query})
        session.append({"role": "assistant", "content": response['FinalAnswer']})
        chat_session[query_request.id] = session

        sec = end - start
        print(f"Agent Execution time: {sec:.4f} seconds")

        calculated_logging_values = calculate_total_tokens(response['WorkflowResponses'])
        calculated_reflection = calculate_total_tokens(response['ReflectedResponse'])

        print("FINAL ANSWER:", response["FinalAnswer"])
        print("IS_WEB VALUE:", is_web)

        query_log_id = service.dbAccess.sql_add_query_log(LogModel(
            UserQuery=query_request.query,
            AIResponse=response['FinalAnswer'],
            AnsweringModel=answeringAgent.model,           # agenticRag → answeringAgent
            ReflectionModel=answeringAgent.reflection_model,  # agenticRag → answeringAgent
            NodeStage=response['NodeStage'],
            AnsweringTotalInputToken=calculated_logging_values[0],
            AnsweringTotalOutputToken=calculated_logging_values[1],
            ReflectionTotalInputToken=calculated_reflection[0],
            ReflectionTotalOutputToken=calculated_reflection[1],
            TotalProcessingTime=sec,
            AnsweringTotalToolCalls=calculated_logging_values[2],
            TimeStamp=datetime.now(),
            ServiceProviderId=answeringAgent.providerId,      # agenticRag → answeringAgent
            ReflectionProviderId=answeringAgent.reflection_id, # agenticRag → answeringAgent
            IsWebSearch=is_web,
            UserId=query_request.user_id
        ))
        if query_log_id:
            print(f"successfully logged query with id: {query_log_id}")
            if query_request.save_history:
                # Use first message in this session as the title; keep it for all subsequent messages
                existing = db.query(ConversationChatHistory).filter(
                    ConversationChatHistory.session_id == query_request.id
                ).first()
                session_title = existing.session_title if existing else query_request.query[:60]
                chat_hist_id = service.dbAccess.sql_add_chat_hist(ConversationHistory(
                    user_id = query_request.user_id,
                    session_id = query_request.id,
                    user_message = query_request.query,
                    session_title = session_title,
                    ai_response = response["FinalAnswer"],
                    timestamp = datetime.now()
                ))
                if chat_hist_id:
                    print(f"successfully logged chat history with id: {chat_hist_id}")
                else:
                    print("unsuccessful logging chat history")
        else:
            print("unsuccessful logging")

        return {
            "text": response["FinalAnswer"],
            "references": response.get("References", []),
            "queryLogId": query_log_id
        }
    except Exception as e:
        print(e)
        err_str = str(e).lower()
        if "429" in err_str or "rate limit" in err_str or "ratelimitreached" in err_str:
            return {
                "text" : "Sorry, the system is currently busy. This may be due to high traffic. Please try again later.",
                "references": [],
                "queryLogId": None
            }
        return {
            "text": "Sorry I cannot answer your inquiry as of this moment. Hoping for your kind consideration.",
            "references": [],
            "queryLogId": None
        }

# this endpoint deletes a document from the vectordb
@app.delete("/deleteDocument")
async def deleteDocument(id: int) -> str:
    try: 
        document = service.dbAccess.sql_get_interpreted(DocumentId=id)
        service.embedder.delete_document(document[0], id)
        return "Successfully deleted documents"
    except Exception as e:
        print(e)
        return "Failed to delete"

# reload so the service picks up changes made    
@app.put("/reload-prompts")
async def reload_prompts():
    try:
        fresh_prompts = service.dbAccess.sql_get_system_prompt()
        service.system_prompts = {row[2]: row[1] for row in fresh_prompts}
        return "Success"
    except Exception as err:
        raise HTTPException(status_code=400, detail=f"{err}")

# this endpoint deletes the session history of a user
@app.delete("/deleteSession")
async def deleteSession(session_id : str) -> bool: 
    try:
        del chat_session[session_id]
        return True
    except KeyError:
        return False
    except:
        return False

@app.get("/sessions")
def get_all_sessions(user_id: str, db: Session = Depends(get_db)):
    # Group by session_id to get a list of all distinct chats
    sessions = db.query(
        ConversationChatHistory.session_id,
        func.max(ConversationChatHistory.session_title).label("title"),
        func.max(ConversationChatHistory.timestamp).label("last_activity"),
        func.count(ConversationChatHistory.id).label("exchange_count")
    ).filter(ConversationChatHistory.user_id == user_id)\
     .group_by(ConversationChatHistory.session_id)\
     .order_by(func.max(ConversationChatHistory.timestamp).desc()).all()

    return [
        {
            "session_id": s.session_id,
            "title": s.title,
            "last_activity": s.last_activity.isoformat() if s.last_activity else None,
            "message_count": s.exchange_count * 2
        }
        for s in sessions
    ]

@app.get("/history")
def get_history(user_id: str, session_id: str, db: Session = Depends(get_db)):
    # Explicitly filter by both to ensure you get the correct thread
    history = db.query(ConversationChatHistory).filter(
        ConversationChatHistory.user_id == user_id,
        ConversationChatHistory.session_id == session_id
    ).order_by(ConversationChatHistory.timestamp.asc()).all()
    
    if not history:
        return [] # Return empty list instead of 404 to avoid frontend crashes
    return history
    #return [history]

@app.delete("/sessions/{user_id}/{session_id}")
def delete_session(user_id: str, session_id: str, db: Session = Depends(get_db)):
    # Delete all messages belonging to this session
    result = db.query(ConversationChatHistory).filter(
        ConversationChatHistory.user_id == user_id,
        ConversationChatHistory.session_id == session_id
    ).delete()
    
    db.commit()
    
    if result == 0:
        raise HTTPException(status_status=404, detail="Session not found")
        
    return {"message": "Session deleted successfully"}


if __name__ == "__main__":
    uvicorn.run(app, host="127.0.0.1", port=8000)
