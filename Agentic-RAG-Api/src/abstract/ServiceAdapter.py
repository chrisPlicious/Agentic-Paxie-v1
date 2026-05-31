from abc import ABC, abstractmethod
class IServiceAIProvider(ABC):
    # this method serves as the abstract method for returning llms to be used by agents
    @abstractmethod
    def get_llm(self):
        pass