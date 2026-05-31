from abc import ABC, abstractmethod
import pypdf
import io
from langchain_core.messages import HumanMessage
import base64
import uuid
from langchain_text_splitters import RecursiveCharacterTextSplitter
from src.model.credentials import AuthAICredentials
from src.factory.ProviderFactory import AIProviderFactory
import src.services_initialization as service
from src.utilities.logging_helper import calculate_text_token, calculate_total_tokens
from PIL import Image
from docx import Document as DocxDocument
from openpyxl import load_workbook

class IEmbedding(ABC):
    # this method returns a string - this reads a byte into a pdf then extracts its contents
    # moreover this method is capable of feedings images into llms to elicit a text response
    @abstractmethod
    async def bytes_to_pdf_text(self, file_bytes: bytes):
        try:
            text_count = 0
            image_input_count = 0
            image_output_count = 0
            reader = pypdf.PdfReader(io.BytesIO(file_bytes))
            text = ""
            for page in reader.pages:
                response = ""
                content_block=[
                    {
                        "type": "text",
                        "text": """                
                        Role
                        Act as a high-precision document digitizer specialized in Software UI and Technical Diagrams.
                        
                        ask
                        Transcribe and describe the attached image into a structured Markdown format for text embedding.
                        
                        Extraction Requirements
                        1. Document Metadata: Identify type (e.g., UI Tutorial, Flowchart, System Architecture, Dashboard).
                        2. Verbatim Text: Extract ALL text. Group by UI element (Buttons, Tooltips, Headers) or Diagram node. 
                        3. Visual Hierarchy: 
                        - For UI: Use [Component] -> [Label/Text] -> [State: e.g., active, disabled].
                        - For Diagrams: Use [Source Node] --(Relationship/Arrow Label)--> [Target Node].
                        4. Sequential Logic: If a tutorial, list steps as "Step X of Y: [Action]".
                        5. Data Points: Extract all table data, chart values, and coordinates into Markdown tables.
                        
                        Technical Constraints
                        - Format: Use Markdown (headers, bullet points, tables).
                        - Style: Be clinical, dense, and factual. Use keywords that a user would use in a search query.
                        - No Interpretation: Describe "Button labeled 'Submit' is red"; do not say "The red button suggests an error or importance."
                        - Spatial Context: Use relative positioning (e.g., "Top-right sidebar contains...") only if it defines the functional relationship.
                        - Maximum Output: Response must not exceed 1000 tokens. Be concise and prioritize the most relevant content.
                        
                        Output Structure
                        - Image Type: [Type]
                        - Text Content: [Verbatim List]
                        - Structural/Logic Flow: [Diagram logic or UI path]
                        - Detailed Data: [Tables/Values]"""
                        
                        
                    }
                ]
                for img in page.images.keys():
                    try:
                        image_b64 = base64.b64encode(page.images[img].data).decode('utf-8')
                        img_type = page.images[img].name.split('.')[-1]

                        if img_type == 'jp2':
                            image = Image.open(io.BytesIO(page.images[img].data))
                            if image.mode in ('RGBA', 'P'):
                                image = image.convert('RGB')
                            buffer = io.BytesIO()
                            image.save(buffer, format='JPEG')
                            image_b64 = base64.b64encode(buffer.getvalue()).decode('utf-8')
                            img_type = 'jpeg'

                        if img_type == 'jpg':
                            img_type = 'jpeg'
                        content_block.append({
                            "type" : "image_url",
                            "image_url": {
                                "url" : f"data:image/{img_type};base64,{image_b64}"
                            }
                        })
                    except Exception as e:
                        print(e)
                if len(page.images.keys()) != 0:
                    message = HumanMessage(content=content_block)
                    res = await self.llm.ainvoke([message])   
                    response = res.content + '\n'
                    values = calculate_total_tokens([res])
                    image_input_count += values[0] 
                    image_output_count += values[1]
                text += page.extract_text() + response + "\n\n"
                text_count += calculate_text_token(page.extract_text() + response)
            return {
                "text" : text,
                "text_count" : text_count,
                "image_input_count" : image_input_count,
                "image_output_count" : image_output_count
            }
        except Exception as e :
            print(e)

    @abstractmethod
    async def bytes_to_txt_text(self, file_bytes: bytes):
        try:
            text = file_bytes.decode("utf-8")

            text_count = calculate_text_token(text)

            return {
                "text": text,
                "text_count": text_count,
                "image_input_count": 0,
                "image_output_count": 0
            }
        except Exception as e:
            print(e)

    @abstractmethod
    async def bytes_to_docx_text(self, file_bytes: bytes):
        try:
            file_stream = io.BytesIO(file_bytes)
            doc = DocxDocument(file_stream)

            text = "\n".join([para.text for para in doc.paragraphs])

            return {
                "text": text,
                "text_count": calculate_text_token(text),
                "image_input_count": 0,
                "image_output_count": 0
            }

        except Exception as e:
            print(e)

    @abstractmethod
    async def bytes_to_excel_text(self, file_bytes: bytes):
        try:
            file_stream = io.BytesIO(file_bytes)
            workbook = load_workbook(file_stream, data_only=True)

            text = ""

            for sheet in workbook.worksheets:
                text += f"\nSheet: {sheet.title}\n"

                for row in sheet.iter_rows(values_only=True):
                    row_text = [str(cell) for cell in row if cell is not None]
                    if row_text:
                        text += " | ".join(row_text) + "\n"

            return {
                "text": text,
                "text_count": calculate_text_token(text),
                "image_input_count": 0,
                "image_output_count": 0
            }

        except Exception as e:
            print(e)

    # this method is used to the current llm of an embedding service
    @abstractmethod
    def update_llm(self, credentials: AuthAICredentials):
        try :
            created = AIProviderFactory.create_llm(credentials)
            self.llm = created.get_llm()
        except Exception as e:
            print(e)
            print('Update error - LLM is not updated')
    

    # this method is used to delete a document
    @abstractmethod
    def delete_document(self, content, id):
        text_splitter = RecursiveCharacterTextSplitter(chunk_size=800,
                                                       chunk_overlap=100)
        chunks = text_splitter.split_text(content)
        typeId = uuid.uuid5(self.namespace, str(id))
        docIds = [uuid.uuid5(typeId, str(i)) for i in range(len(chunks))]

        self.vector_store.delete(ids=docIds)
        return True

    