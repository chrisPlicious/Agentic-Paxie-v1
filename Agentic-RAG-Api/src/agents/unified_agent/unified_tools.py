#unified_tools.py
from langchain.tools import tool
import src.services_initialization as service
import urllib.parse
from src.configurationManagement import ConfigurationManagement

config = ConfigurationManagement()
CSHARP_API_URL = config.get_csharp_api_url()

@tool
async def search_mcframe_7(query:str):
    """
            N-PAX Product:
            MCFrame7
                - Description: Flagship Supply Chain Management (SCM) and Product Cost Management platform from Business Engineering Corporation (B-EN-G).
                - Focus: High-precision manufacturing, "shop-floor to top-floor" logistics, and production costing.
                - Sub-Topics: Product Overview Document, Product User Manual.
    """
    context = await service.embedder.search_documents(query, "MCFrame7")
    if context and len(context) != 0:
        # Format results with document info
        formatted_results = []
        for doc in context:
            # Extract filename from metadata
            filename = doc.metadata.get("FileName", "Unknown file")

            # Get document name from SQL database using filename
            doc_info = service.dbAccess.sql_get_document_by_filename(filename)

            if doc_info:
                doc_id = doc_info[0]
                doc_name = doc_info[1]
                is_sensitive = doc_info[2]
                if is_sensitive:
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": None,
                        "is_sensitive": True
                    })
                else:
                    encoded_filename = urllib.parse.quote(doc_name)
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                    })
            else:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": None,
                    "download_url": None
                })
        
        return {
            "source": "MC Frame 7",
            "status": "success",
            "results": formatted_results
        }
    return {
        "source": "MC Frame 7",
        "status": "no_results",
        "results": []
    }

@tool 
async def search_mcframe_ga(query:str):
    """
            N-PAX Product:
            MCFrameGA 
                - Description: A specialized global ERP and accounting solution by Toyo Business Engineering. It bridges local overseas operations with corporate headquarters.
                - Architecture Web-based; designed for manufacturing, trading, and service sectors.
                - Key Features: "Multi-everything" capability (Multiple languages: Thai, Japanese, English, Chinese; Unlimited currencies).
                - Standards: Supports up to 20 accounting standards (IFRS, J-SOX, Thai local tax/e-Tax compliance).
                - Sub-Topics: Product Overview Document, Product User Manual.
    """
    context = await service.embedder.search_documents(query, "MCFrameGA")
    if context and len(context) != 0:
        # Format results with document info
        formatted_results = []
        for doc in context:
            filename = doc.metadata.get("FileName", "Unknown file")
            doc_info = service.dbAccess.sql_get_document_by_filename(filename)

            if doc_info:
                doc_id = doc_info[0]
                doc_name = doc_info[1]
                is_sensitive = doc_info[2]
                if is_sensitive:
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": None,
                        "is_sensitive": True
                    })
                else:
                    encoded_filename = urllib.parse.quote(doc_name)
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                    })
            else:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": None,
                    "download_url": None
                })
        
        return {
            "source": "MC Frame GA",
            "status": "success",
            "results": formatted_results
        }
    return {
        "source": "MC Frame GA",
        "status": "no_results",
        "results": []
    }

@tool 
async def search_motion_board(query: str):
    """
        N-PAX Product:
        MotionBoard is a BI dashboard tool used to visualize and analyze business data in real time through interactive charts and reports.
    """
    context = await service.embedder.search_documents(query, "MotionBoard")
    if context and len(context) != 0:
        # Format results with document info
        formatted_results = []
        for doc in context:
            filename = doc.metadata.get("FileName", "Unknown file")
            doc_info = service.dbAccess.sql_get_document_by_filename(filename)

            if doc_info:
                doc_id = doc_info[0]
                doc_name = doc_info[1]
                is_sensitive = doc_info[2]
                if is_sensitive:
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": None,
                        "is_sensitive": True
                    })
                else:
                    encoded_filename = urllib.parse.quote(doc_name)
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                    })
            else:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": None,
                    "download_url": None
                })
        
        return {
            "source": "Motion Board",
            "status": "success",
            "results": formatted_results
        }
    return {
        "source": "Motion Board",
        "status": "no_results",
        "results": []
    }

@tool
async def search_dr_sum(query:str): 
    """
        N-PAX Product:
        Dr.Sum is a high-speed data analysis platform and data warehouse used to store, aggregate, and process large volumes of business data for reporting and BI tools.
    """
    context = await service.embedder.search_documents(query, "Dr. Sum")
    if context and len(context) != 0:
        # Format results with document info
        formatted_results = []
        for doc in context:
            filename = doc.metadata.get("FileName", "Unknown file")
            doc_info = service.dbAccess.sql_get_document_by_filename(filename)

            if doc_info:
                doc_id = doc_info[0]
                doc_name = doc_info[1]
                is_sensitive = doc_info[2]
                if is_sensitive:
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": None,
                        "is_sensitive": True
                    })
                else:
                    encoded_filename = urllib.parse.quote(doc_name)
                    formatted_results.append({
                        "content": doc.page_content,
                        "filename": filename,
                        "document_id": doc_id,
                        "document_filename": doc_name,
                        "download_url": f"{CSHARP_API_URL}/api/Documents/{encoded_filename}/download"
                    })
            else:
                formatted_results.append({
                    "content": doc.page_content,
                    "filename": filename,
                    "document_filename": None,
                    "download_url": None
                })
        
        return {
            "source": "Dr. Sum",
            "status": "success",
            "results": formatted_results
        }
    return {
        "source": "Dr. Sum",
        "status": "no_results",
        "results": []
    }

