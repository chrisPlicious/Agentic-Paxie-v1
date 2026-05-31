from src.embeddingService import EmbeddingService
from src.data.databaseAccess import DatabaseAccess
from src.services.decryptor import RSAService
from src.model.credentials import AuthAICredentials
from src.configurationManagement import ConfigurationManagement
import base64
from src.factory.ProviderFactory import AIProviderFactory

# singleton 
dbAccess = DatabaseAccess()
config = ConfigurationManagement()
key = dbAccess.sql_get_keys()
decryptor = RSAService(key[2])
system_prompts = {row[2]: row[1] for row in dbAccess.sql_get_system_prompt()}

def _build_credentials(row):
    return AuthAICredentials(
        Provider=row[0],
        ModelName=row[1],
        Temperature=row[2],
        ApiKey=decryptor.cipher_func.decrypt(base64.b64decode(row[3])) if row[3] else None,
        Endpoint=decryptor.cipher_func.decrypt(base64.b64decode(row[4])) if row[4] else None,
        Version=row[5],
        ServiceProviderId=row[6]
    )

answering_credentials = None
try:
    db_answering = dbAccess.sql_get_activated_answering_model()
    if db_answering:
        answering_credentials = _build_credentials(db_answering)
except Exception as e:
    print('Answering model uninitialized:', e)

reflection_credentials = None
try:
    db_reflection = dbAccess.sql_get_activated_reflection_model()
    if db_reflection:
        reflection_credentials = _build_credentials(db_reflection)
except Exception as e:
    print('Reflection model uninitialized:', e)

embedder = EmbeddingService(credentials=AuthAICredentials(
            Provider=config.getKey("DESCRIBE_PROVIDER"),
            ModelName=config.getKey("DESCRIBE_MODEL"),
            Temperature=config.getKey("DESCRIBE_TEMPERATURE"),
            ApiKey=config.getKey("DESCRIBE_API_KEY"),
            Endpoint=config.getKey("DESCRIBE_ENDPOINT"),
            Version=config.getKey("DESCRIBE_VERSION"),
            ServiceProviderId=dbAccess.sql_get_provider_id(config.getKey("DESCRIBE_PROVIDER"))[0]))