from langchain_openai import AzureOpenAIEmbeddings
from langchain_postgres import PGEngine, PGVectorStore, Column
from src.configurationManagement import ConfigurationManagement
import uuid
from langchain_core.documents import Document
from langchain_text_splitters import RecursiveCharacterTextSplitter
from src.model.document import DocumentModel
from src.model.credentials import AuthAICredentials
from data.databaseAccess import DatabaseAccess
from src.abstract.IEmbedding import IEmbedding
from langchain_community.chat_message_histories import SQLChatMessageHistory

class MCFrameGAEmbeddings(IEmbedding):
    # initialization
    def __init__(self, credentials: AuthAICredentials):
        self.config = ConfigurationManagement()
        #self.update_llm(credentials=credentials)
        self.embeddingModel = AzureOpenAIEmbeddings(model=self.config.getKey("EMBEDDING_MODEL"),
                                                    api_key=self.config.getKey("EMBEDDING_KEY"),
                                                    azure_endpoint=self.config.getKey("EMBEDDING_ENDPOINT"),
                                                    api_version="2023-05-15")
        self.connection = "postgresql+psycopg://langchain:langchain@localhost:6024/MCFrameGA"
        self.engine = PGEngine.from_connection_string(url=self.connection)
        self.namespace = uuid.UUID("99999999-1111-2222-3333-198765432109")
        try:
            self.engine.init_vectorstore_table(
                table_name="NpaxTable",
                vector_size=1536,
                metadata_columns=[Column(name="doc_type", data_type="TEXT")]
            )
        except:
            print("Table already initialized")  
        self.vector_store = PGVectorStore.create_sync(
            engine=self.engine
            , table_name="NpaxTable"
            , embedding_service=self.embeddingModel
        )
    
    def add_document(self, document: DocumentModel):
        extracted = self.bytes_to_pdf_text(document.file)
        text_splitter = RecursiveCharacterTextSplitter(chunk_size=1000,
                                                       chunk_overlap=100)
        chunks = text_splitter.split_text(extracted)
        typeId = uuid.uuid5(self.namespace, str(id))
        print(typeId)
        docIds = [uuid.uuid5(typeId, str(i)) for i in range(len(chunks))]

        documents = [Document(page_content=chunk) for chunk in chunks]
        self.vector_store.add_documents(documents=documents,
                                        ids=docIds)
        DatabaseAccess().sql_insert_interpreted_content(DocumentId=document.id, InterpretedContent=extracted)

    async def search_documents(self, query):
        print(f"MCFrame7 search started....")
        result = await self.vector_store.asimilarity_search(
            query=query
            , k=8
        )
        return result
    
    def delete_document(self, content):
        return super().delete_document(content)
    
    def update_llm(self, credentials):
        return super().update_llm(credentials)
    
    def bytes_to_pdf_text(self, file_bytes):
        return super().bytes_to_pdf_text(file_bytes)
