from dotenv import load_dotenv
import os
class ConfigurationManagement:
    def __init__(self):
        load_dotenv()

    # function to use to stop rewriting code for getting keys
    # did not erase other functions due to some classes still using it
    def getKey(self, name):
        return os.getenv(name)


    # these functions below are not used anymore
    # these are not deleted as there are still some dependents on the codebase
    def checkKey(self, name):
        if os.getenv(name):
            return True
        return False

    def getPineconeKey(self):
        key = os.getenv('PINECONE')
        if key:
            return key
        return ""

    def getIndexHost(self):
        key = os.getenv('INDEX_HOST')
        return key

    def getPineconeEnv(self):
        key = os.getenv('PINECONE_ENV')
        return key
    
    def getIndex(self):
        key = os.getenv('INDEX_NAME')
        return key

    def getApiKey(self):
        return os.getenv('API_KEY')
    
    def getAiModel(self):
        return os.getenv('MODEL')
    
    def getEndpoint(self):
        return os.getenv('ENDPOINT')
    
    def checkConfigValues(self):
        model = os.getenv('MODEL')
        api_key = os.getenv('API_KEY')
        endpoint = os.getenv('ENDPOINT')
        if not model or not api_key or not endpoint:
            return False
        return True
    
    def get_csharp_api_url(self):
        return os.getenv('CSHARP_API_URL')
        