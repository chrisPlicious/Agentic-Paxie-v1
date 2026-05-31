from langchain.tools import tool
import src.services_initialization as service


@tool
async def SearchMCFrameGADocuments(query: str):
    """
        Get Comprehensive MC Frame information
    """
    context = await service.mcframeGAEmbeddings.search_documents()
    return {
        "source": "N-Pax jobs, job openings, and career opportunities",
        "results" : context
    }