from src.configurationManagement import ConfigurationManagement
from langchain_text_splitters import RecursiveCharacterTextSplitter
from langchain_openai import AzureOpenAIEmbeddings
from langchain_core.documents import Document
from langchain_postgres import PGVectorStore, PGEngine, Column
import uuid
import time
from src.model.document import DocumentModel
from src.model.credentials import AuthAICredentials
from src.abstract.IEmbedding import IEmbedding
from src.data.databaseAccess import DatabaseAccess
from src.model.embedding_log import EmbeddingLog
from datetime import datetime
from langchain_postgres.v2.indexes import HNSWIndex
import src.services_initialization as service

class EmbeddingService(IEmbedding):
    # initialization
    def __init__(self, credentials: AuthAICredentials):
        self.config = ConfigurationManagement()
        self.update_llm(credentials=credentials)
        self.model = self.config.getKey("EMBEDDING_MODEL")
        self.model_provider = service.dbAccess.sql_get_provider_id(self.config.getKey("EMBEDDING_PROVIDER"))[0]
        self.llm_name = credentials.ModelName
        self.current_credentials = credentials
        self.embeddingModel = AzureOpenAIEmbeddings(model=self.config.getKey("EMBEDDING_MODEL"),
                                                    api_key=self.config.getKey("EMBEDDING_KEY"),
                                                    azure_endpoint=self.config.getKey("EMBEDDING_ENDPOINT"),
                                                    api_version="2023-05-15")
        self.connection = "postgresql+psycopg://langchain:langchain@postgres:5432/DocumentIngestion"
        self.engine = PGEngine.from_connection_string(url=self.connection)
        self.namespace = uuid.UUID("99999999-1111-2222-3333-198765432109")
        try:
            self.engine.init_vectorstore_table(table_name="NpaxTable",
                vector_size=1536,
                metadata_columns=[Column(name="doc_type", data_type="TEXT"), Column(name="FileName", data_type="TEXT")])
        except:
            print("Table already initialized")  
        index = HNSWIndex(name='npax-index') 
        self.vector_store = PGVectorStore.create_sync(
            engine=self.engine
            , table_name="NpaxTable"
            , embedding_service=self.embeddingModel
            , metadata_columns=["doc_type", "FileName"]
        )
        if not self.vector_store.is_valid_index(index.name):
            print('Initialized HNSWIndex')
            self.vector_store.apply_vector_index(index)
        
    async def add_document(self, document: DocumentModel):
        if document.name.lower().endswith(".pdf"):
            data_extracted = await self.bytes_to_pdf_text(document.file)
        elif document.name.lower().endswith(".txt"):
            data_extracted = await self.bytes_to_txt_text(document.file)
        elif document.name.lower().endswith(".docx"):
            data_extracted = await self.bytes_to_docx_text(document.file)
        elif document.name.lower().endswith(".xlsx"):
            data_extracted = await self.bytes_to_excel_text(document.file)
        else:
            raise Exception("Unsupported document type")

        text_splitter = RecursiveCharacterTextSplitter(chunk_size=800,
                                                       chunk_overlap=100)
        chunks = text_splitter.split_text(data_extracted['text'])
        typeId = uuid.uuid5(self.namespace, str(document.id))
        print(typeId)
        docIds = [uuid.uuid5(typeId, str(i)) for i in range(len(chunks))]

        documents = [Document(page_content=chunk, metadata={"doc_type" : document.doc_type, "langchain_metadata": document.doc_type, "FileName" : document.name}) for chunk in chunks]
        await self.vector_store.aadd_documents(documents=documents, ids=docIds)
        DatabaseAccess().sql_inserted_embedding_log(EmbeddingLog(
            DocumentName=document.name,
            EmbeddingModel=self.model,
            EmbeddingProviderId=self.model_provider,
            LLMProviderId=self.current_credentials.ServiceProviderId,
            LLMModel=self.current_credentials.ModelName,
            TextTokenCount=data_extracted['text_count'],
            ImageTextTokenInput=data_extracted['image_input_count'],
            ImageTextTokenOutput=data_extracted['image_output_count'],
            ProductName=document.productName,
            TimeStamp=datetime.now()
        ))
        DatabaseAccess().sql_insert_interpreted_content(DocumentId=document.id, InterpretedContent=data_extracted['text'])

    async def add_document_with_text(self, document: DocumentModel, text: str, metadata: dict):
        """
        Embeds a document using pre-extracted text (e.g. from OCR pipeline).
        Skips the text-extraction step and goes straight to chunking + vector store.
        Called by IngestionPipeline after a successful verification.
        """
        text_splitter = RecursiveCharacterTextSplitter(chunk_size=800, chunk_overlap=100)
        chunks = text_splitter.split_text(text)
        typeId = uuid.uuid5(self.namespace, str(document.id))
        print(typeId)
        docIds = [uuid.uuid5(typeId, str(i)) for i in range(len(chunks))]

        documents = [
            Document(
                page_content=chunk,
                metadata={"doc_type": document.doc_type, "langchain_metadata": document.doc_type, "FileName": document.name},
            )
            for chunk in chunks
        ]
        await self.vector_store.aadd_documents(documents=documents, ids=docIds)
        DatabaseAccess().sql_inserted_embedding_log(EmbeddingLog(
            DocumentName=document.name,
            EmbeddingModel=self.model,
            EmbeddingProviderId=self.model_provider,
            LLMProviderId=self.current_credentials.ServiceProviderId,
            LLMModel=self.current_credentials.ModelName,
            TextTokenCount=float(len(text.split())),
            ImageTextTokenInput=0.0,
            ImageTextTokenOutput=0.0,
            ProductName=document.productName,
            TimeStamp=datetime.now(),
            OcrApplied=metadata.get("ocr_applied", False),
            ConversionMethod=metadata.get("conversion_method", "native"),
            VerificationStatus=metadata.get("verification_status", "Passed"),
        ))
        DatabaseAccess().sql_insert_interpreted_content(DocumentId=document.id, InterpretedContent=text)

    async def search_documents(self, query: str, doc_filter: str):
        print(f"{doc_filter} search started....")
        d = time.time()
        result = await self.vector_store.asimilarity_search(
            query=query
            , k=6
            , filter={"doc_type": doc_filter}

        )
        b = time.time()
        print(f"Vector Execution time: {b - d:.4f} seconds")
        return result
    
    def delete_document(self, content, id):
        return super().delete_document(content, id=id)
    
    def update_llm(self, credentials):
        return super().update_llm(credentials)
    
    def bytes_to_pdf_text(self, file_bytes):
        return super().bytes_to_pdf_text(file_bytes)
    
    def bytes_to_txt_text(self, file_bytes):
        return super().bytes_to_txt_text(file_bytes)
    
    def bytes_to_docx_text(self, file_bytes):
        return super().bytes_to_docx_text(file_bytes)
    
    def bytes_to_excel_text(self, file_bytes):
        return super().bytes_to_excel_text(file_bytes)