#databaseAccess.py
import os
import pyodbc   
from src.model.logs import LogModel
from src.model.conversationhistory import ConversationHistory
from src.configurationManagement import ConfigurationManagement
from src.model.embedding_log import EmbeddingLog
import psycopg
# this class serves as the database access to MS SQL 

class DatabaseAccess:
    def __init__(self):
        self.config = ConfigurationManagement()
        self.server = self.config.getKey("SERVER")
    # queries active jobs 
    def sql_get_jobs(self):
        conn = self.db_get_connection()
        cursor = conn.cursor()
        cursor.execute('SELECT "JobTitle", "JobDescription", "JobRequirements" FROM "JobOpenings" WHERE "IsActive" = TRUE')
        rows = cursor.fetchall()
        conn.close()
        print(rows)
        return rows
    
    # queries documents
    def sql_get_documents(self):
        conn = self.db_get_connection()
        cursor = conn.cursor()
        cursor.execute('SELECT * FROM "Documents"')
        rows =  cursor.fetchall()
        conn.close()
        return rows

    # queries documents by id 
    def sql_get_document_by_id(self, id : int):
        conn = self.db_get_connection()
        cursor = conn.cursor()
        query = """
            SELECT * 
                FROM "Documents" AS doc
                INNER JOIN "DocumentTags" AS tag
                ON doc."DocumentTagsId" = tag."Id"
            WHERE doc."DocumentId" = ?
            """
        query = self.modify_query(query=query)
        cursor.execute(query, (id,))
        rows = cursor.fetchone()
        conn.close()
        return rows

        
    def _sql_get_activated_by_type(self, model_type: int):
        conn = self.db_get_connection()
        cursor = conn.cursor()
        query = """
            SELECT prov."Name", acc."ModelName", acc."Temperature", acc."ApiKey", acc."ApiEndpoint",
                acc."ApiVersion", prov."Id"
            FROM "AccountProviders" AS acc
            INNER JOIN "ServiceProviders" as prov
            ON prov."Id" = acc."ServiceProviderId"
            WHERE acc."IsImplemented" = TRUE AND acc."ModelType" = ?;
        """
        query = self.modify_query(query=query)
        cursor.execute(query, (model_type,))
        rows = cursor.fetchone()
        conn.close()
        return rows
    
    def sql_get_activated_answering_model(self):
        return self._sql_get_activated_by_type(model_type=0)

    def sql_get_activated_reflection_model(self):
        return self._sql_get_activated_by_type(model_type=1)
    
    def sql_get_keys(self):
        conn = self.db_get_connection()
        cursor = conn.cursor()
        cursor.execute('SELECT * FROM "Keys"')
        rows = cursor.fetchone()
        conn.close()
        return rows
    
    def sql_get_model(self, id : int):
        conn = self.db_get_connection()
        cursor = conn.cursor()
        query = """
            SELECT  prov."Name", acc."ModelName", acc."Temperature", acc."ApiKey", acc."ApiEndpoint", 
                    acc."ApiVersion", prov."Id"
            FROM "AccountProviders" AS acc
            INNER JOIN "ServiceProviders" as prov
            ON prov."Id" = acc."ServiceProviderId"
            WHERE acc."Id" = ?;
        """
        query = self.modify_query(query=query)
        cursor.execute(query, (id,))
        rows = cursor.fetchone()
        conn.close()
        return rows

    def sql_add_query_log(self, data: LogModel):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query = """
            INSERT INTO "QueryLogs"
            ("UserQuery", "AIResponse", "AnsweringModel", "ReflectionModel", "NodeStage", "AnsweringTotalInputToken",
            "AnsweringTotalOutputToken", "ReflectionTotalInputToken", "ReflectionTotalOutputToken", "TotalProcessingTime",
            "AnsweringTotalToolCalls", "TimeStamp", "ServiceProviderId", "ReflectionProviderId", "UserId")
            VALUES(?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
            RETURNING "Id"
            """
            query = self.modify_query(query=query)
            params = (data.UserQuery, data.AIResponse, data.AnsweringModel, data.ReflectionModel, data.NodeStage, data.AnsweringTotalInputToken,
                      data.AnsweringTotalOutputToken, data.ReflectionTotalInputToken, data.ReflectionTotalOutputToken, data.TotalProcessingTime,
                      data.AnsweringTotalToolCalls, data.TimeStamp, data.ServiceProviderId, data.ReflectionProviderId, data.UserId)
            cursor.execute(query, params)
            row = cursor.fetchone()
            query_log_id = row[0] if row else None
            conn.commit()
            conn.close()    
            return query_log_id
        except Exception as e:
            conn.rollback()
            return False
        
    def sql_add_chat_hist(self, data: ConversationHistory):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query = """
            INSERT INTO "ConversationHistories"(
            user_id, session_id, session_title, user_message, ai_response, "timestamp")
            VALUES (?, ?, ?, ?, ?, ?)
            RETURNING "id"
            """
            query = self.modify_query(query=query)
            params = (data.user_id, data.session_id, data.session_title, data.user_message, data.ai_response, data.timestamp)
            cursor.execute(query, params)
            row = cursor.fetchone()
            chat_hist_id = row[0] if row else None
            conn.commit()
            conn.close()    
            return chat_hist_id
        except Exception as e:
            print(e)
            conn.rollback()
            return False
        
    def sql_get_chat_hist(self, UserID: str):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query ="""
                SELECT 
                    session_id
	            FROM "ConversationHistories"
                WHERE 
                    user_id = ?
                    """
            query = self.modify_query(query=query)
            cursor.execute(query, (UserID, ))
            rows = cursor.fetchone()
            conn.close()
            return rows
        except Exception as e :
            print(e)
            return False  
        
    def sql_insert_interpreted_content(self, DocumentId: int, InterpretedContent : str):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query ="""
                UPDATE "Documents"
                SET "InterpretedContent" = ?
                WHERE "DocumentId" = ?
                    """
            query = self.modify_query(query=query)
            cursor.execute(query, (InterpretedContent, DocumentId))
            conn.commit()
            conn.close()
            return True
        except Exception as e :
            print(e)
            return False
            
    def sql_get_interpreted(self, DocumentId: int):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query ="""
                SELECT "InterpretedContent"
                FROM "Documents"
                WHERE "DocumentId" = ?
                    """
            query = self.modify_query(query=query)
            cursor.execute(query, (DocumentId, ))
            row = cursor.fetchone()
            conn.close()
            return row
        except Exception as e :
            print(e)
            return False        

    def sql_inserted_embedding_log(self, data : EmbeddingLog):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query ="""
            INSERT INTO "EmbeddingLogs"(
                "DocumentName", "EmbeddingModel", "LLMModel", "TextTokenCount",
                "ImageTextTokenInput", "ImageTextTokenOutput", "ProductName", "TimeStamp",
                "EmbeddingProviderId", "LLMProviderId",
                "OcrApplied", "ConversionMethod", "VerificationStatus"
            )
            VALUES(?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?);
                    """

            query = self.modify_query(query=query)
            cursor.execute(query, (
                data.DocumentName, data.EmbeddingModel, data.LLMModel, data.TextTokenCount,
                data.ImageTextTokenInput, data.ImageTextTokenOutput, data.ProductName,
                data.TimeStamp, data.EmbeddingProviderId, data.LLMProviderId,
                data.OcrApplied, data.ConversionMethod, data.VerificationStatus,
            ))
            conn.commit()
            conn.close()
            return True
        except Exception as e :
            print(e)
            return False

    def sql_update_document_ingestion_status(
        self, document_id: int, status: str, log: str,
        ocr_applied: bool, page_count: int, conversion_method: str
    ):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query = """
                UPDATE "Documents"
                SET "VerificationStatus" = ?, "VerificationLog" = ?,
                    "OcrApplied" = ?, "PageCount" = ?, "ConversionMethod" = ?
                WHERE "DocumentId" = ?
            """
            query = self.modify_query(query)
            cursor.execute(query, (status, log, ocr_applied, page_count, conversion_method, document_id))
            conn.commit()
            conn.close()
            return True
        except Exception as e:
            print(f"sql_update_document_ingestion_status error: {e}")
            return False
    
    def sql_get_provider_id(self, providerName : str):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query = """
                SELECT "Id"
                FROM "ServiceProviders"
                WHERE "Name" = ?
            """
            query = self.modify_query(query=query)
            cursor.execute(query, (providerName,))
            row = cursor.fetchone()
            return row
        except Exception as error:
            print(error)
    
    def pg_db_get_connection(self):
        host = os.environ.get("DATABASE_HOST", "localhost")
        port = os.environ.get("DATABASE_PORT", "6024")
        db = os.environ.get("DATABASE_NAME", "NpaxChatAssistant")
        user = os.environ.get("DATABASE_USER", "langchain")
        password = os.environ.get("DATABASE_PASSWORD", "langchain")
        return psycopg.connect(conninfo=f"host={host} port={port} dbname={db} user={user} password={password}")
    
    def pg_db_get_identity_connection(self):
        host = os.environ.get("DATABASE_HOST", "localhost")
        port = os.environ.get("DATABASE_PORT", "6024")
        db = os.environ.get("DATABASE_NAME", "NpaxIdentity")
        user = os.environ.get("DATABASE_USER", "langchain")
        password = os.environ.get("DATABASE_PASSWORD", "langchain")
        return psycopg.connect(conninfo=f"host={host} port={port} dbname={db} user={user} password={password}")
    
    def pg_get_user_identity(self):
        conn = self.db_get_identity_connection()
        cursor = conn.cursor()
        cursor.execute('SELECT "FirstName", "LastName", "CreateAt", "UserName", "NormalizedUserName", "Email" FROM "AppUsers"')
        rows = cursor.fetchone()
        conn.close()
        return rows
    
    def sql_db_get_connection(self):
        return pyodbc.connect(
                r"Driver={ODBC Driver 18 for SQL Server};"
                fr"Server={self.server};"
                r"Database=NpaxChatAssistant;"
                r"Integrated Security = true"
        )
    
    def sql_get_feature_flag(self, flag_name: str):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()

            query = """
                SELECT "IsEnabled"
                FROM "FeatureFlags"
                WHERE "Name" = ?
            """

            query = self.modify_query(query=query)
            cursor.execute(query, (flag_name,))
            row = cursor.fetchone()

            conn.close()

            if row:
                return row[0]

            return False

        except Exception as e:
            print("Feature flag error:", e)
            return False
    
    def sql_get_system_prompt(self):
        try:
            conn = self.db_get_connection()
            cursor = conn.cursor()
            query = """
                SELECT "Id", "SystemPrompt", "AgentType"
                FROM "AgentSystemPrompts"
            """
            cursor.execute(query)
            rows = cursor.fetchall()
            conn.close()
            return rows
        except Exception as e:
            print("Error fetching system prompts", e)
            return []
        
    def sql_get_document_by_filename(self, filename: str):
        try:
            conn = self.pg_db_get_connection()
            cursor = conn.cursor()
            query = """
                SELECT "DocumentId", "FileName", "IsSensitive"
                FROM public."Documents"
                WHERE "FileName" = %s
            """
            cursor.execute(query, (filename,))
            row = cursor.fetchone()
            conn.close()

            return row
        except Exception as e:
            print("Error fetching document by filename:", e)
            return None
        
    def db_get_connection(self):
        try :
            return self.pg_db_get_connection()
        except Exception as thrown:
            print(thrown)
            return self.sql_db_get_connection()

    def db_get_identity_connection(self):
        try :
            return self.pg_db_get_identity_connection()
        except Exception as thrown:
            print(thrown)
            return self.pg_db_get_identity_connection()
        
    def modify_query(self, query: str):
        if isinstance(self.db_get_connection(), psycopg.Connection):
            return query.replace('?', '%s')
        return query
