#agentTools.py
from langchain.tools import tool, ToolRuntime
import src.services_initialization as service
import urllib.parse
from src.configurationManagement import ConfigurationManagement

# tools in this section are described via docstring for an llm to understand
# moreover, it has filters for searching document e.g. company_profile, company_management
config = ConfigurationManagement()
CSHARP_API_URL = config.get_csharp_api_url()

@tool
async def get_active_job_postings():
    """
        Get current N-PAX jobs, job openings and career opportunities.
    """
    print('Database job retrieval initiated')
    return {
        "source": "N-Pax jobs, job openings, and career opportunities",
        "results" : service.dbAccess.sql_get_jobs()
    }

@tool
async def search_company_profile(query:str):
    """
        Search company history, mission, vision, and background.
    """
    context = await service.embedder.search_documents(query, "Company_Profile")
    formatted_results = []
    for doc in context:
        filename = doc.metadata.get("FileName", "Unknown file")
        doc_info = service.dbAccess.sql_get_document_by_filename(filename)

        if doc_info:
            doc_name = doc_info[1]
            is_sensitive = doc_info[2]
            if is_sensitive:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": None,
                    "is_sensitive": True
                })
            else:
                encoded_filename = urllib.parse.quote(doc_name)
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                })
        else:
            formatted_results.append({
                "content": doc.page_content,
                "filename": filename,
                "download_url": None
            })
    
    return {
        "source": "Product Service Profile",
        "results": formatted_results  # Note: use 'results' (plural) for consistency
    }

@tool
async def search_company_management(query:str):
    """
        Search executives, leadership team, and key people.
    """
    context = await service.embedder.search_documents(query, "Company_Management")
    formatted_results = []
    for doc in context:
        filename = doc.metadata.get("FileName", "Unknown file")
        doc_info = service.dbAccess.sql_get_document_by_filename(filename)

        if doc_info:
            doc_name = doc_info[1]
            is_sensitive = doc_info[2]
            if is_sensitive:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": None,
                    "is_sensitive": True
                })
            else:
                encoded_filename = urllib.parse.quote(doc_name)
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                })
        else:
            formatted_results.append({
                "content": doc.page_content,
                "filename": filename,
                "download_url": None
            })
    
    return {
        "source": "Product Service Profile",
        "results": formatted_results  # Note: use 'results' (plural) for consistency
    }

@tool
async def search_product_service(query: str):
    """
        Search N-PAX products, services, and technical solutions.
    """
    context = await service.embedder.search_documents(query, "Product_Service_Profile")
    formatted_results = []
    for doc in context:
        filename = doc.metadata.get("FileName", "Unknown file")
        doc_info = service.dbAccess.sql_get_document_by_filename(filename)

        if doc_info:
            doc_name = doc_info[1]
            is_sensitive = doc_info[2]
            if is_sensitive:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": None,
                    "is_sensitive": True
                })
            else:
                encoded_filename = urllib.parse.quote(doc_name)
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                })
        else:
            formatted_results.append({
                "content": doc.page_content,
                "filename": filename,
                "download_url": None
            })
    
    return {
        "source": "Product Service Profile",
        "results": formatted_results  # Note: use 'results' (plural) for consistency
    }

@tool
async def search_company_policy(query:str):
    """
        Search company policies, rules, and guidelines.
    """
    context = await service.embedder.search_documents(query, "Policy_Profile")
    formatted_results = []
    for doc in context:
        filename = doc.metadata.get("FileName", "Unknown file")
        doc_info = service.dbAccess.sql_get_document_by_filename(filename)

        if doc_info:
            doc_name = doc_info[1]
            is_sensitive = doc_info[2]
            if is_sensitive:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": None,
                    "is_sensitive": True
                })
            else:
                encoded_filename = urllib.parse.quote(doc_name)
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": doc_name,
                    "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                })
        else:
            formatted_results.append({
                "content": doc.page_content,
                "filename": filename,
                "download_url": None
            })
    
    return {
        "source": "Product Service Profile",
        "results": formatted_results  # Note: use 'results' (plural) for consistency
    }

