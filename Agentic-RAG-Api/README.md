# Python Chat Assistant API

An intelligent RAG (Retrieval-Augmented Generation) chatbot API for N-PAX Cebu Corporation. This FastAPI-based system combines LangChain agents with vector embeddings to provide accurate, context-aware responses about company information, policies, products, and job openings.

## Features

- 🤖 **Agentic RAG System** - LangChain agent with specialized tools for different document types
- 📚 **Vector Search** - PostgreSQL + pgvector for efficient semantic search
- 💬 **Session Management** - Maintains conversation context across multiple messages
- 📄 **Document Ingestion** - PDF upload and processing with automatic chunking
- 🔍 **Multi-Domain Search** - Separate tools for company profile, management, policies, products, and jobs
- ⚡ **Async Support** - Asynchronous processing for better performance
- 🎯 **Azure OpenAI Integration** - Powered by Azure OpenAI for embeddings and chat completion

## Architecture

The system uses:

- **FastAPI** for the REST API layer
- **LangChain** for agent orchestration and document processing
- **PostgreSQL + pgvector** for vector storage and similarity search
- **Azure OpenAI** for embeddings and LLM capabilities
- **SQL Server** for structured data (job postings)

## Prerequisites

- Python 3.8+
- PostgreSQL with pgvector extension
- SQL Server (LocalDB or full instance)
- Azure OpenAI API access

## Installation

1. **Clone the repository:**

```bash
git clone https://github.com/IceyIvy/PythonChatAssistant.Api.git
cd PythonChatAssistant.Api
```

2. **Create and activate virtual environment:**

```bash
# Windows
python -m venv venv
venv\Scripts\activate

# macOS/Linux
python3 -m venv venv
source venv/bin/activate
```

3. **Install dependencies:**

```bash
pip install -r requirements.txt
```

4. **Set up PostgreSQL with pgvector:**

```sql
CREATE DATABASE langchain;
CREATE USER langchain WITH PASSWORD 'langchain';
GRANT ALL PRIVILEGES ON DATABASE langchain TO langchain;

-- Enable pgvector extension
CREATE EXTENSION vector;
```

5. **Set up SQL Server database:**

```sql
CREATE DATABASE NpaxChatAssistant;

-- Create JobOpenings table
CREATE TABLE JobOpenings (
    JobId INT PRIMARY KEY IDENTITY(1,1),
    JobTitle NVARCHAR(200),
    JobDescription NVARCHAR(MAX),
    JobRequirements NVARCHAR(MAX),
    IsActive BIT DEFAULT 1
);

-- Create Documents table
CREATE TABLE Documents (
    DocumentId INT PRIMARY KEY IDENTITY(1,1),
    DocumentName NVARCHAR(200),
    UploadDate DATETIME,
    DocumentData VARBINARY(MAX),
    DocumentSize INT,
    DocumentType NVARCHAR(100)
);
```

6. **Configure environment variables:**

Create a `.env` file in the root directory:

```env
# Azure OpenAI Configuration
API_KEY=your_azure_openai_api_key
ENDPOINT=https://your-resource.openai.azure.com/
MODEL=your-deployment-name
VERSION=2023-05-15

# Embedding Model Configuration
EMBEDDING_KEY=your_embedding_api_key
EMBEDDING_ENDPOINT=https://your-embedding-resource.openai.azure.com/
EMBEDDING_MODEL=text-embedding-ada-002

# Database Configuration (optional if using defaults)
# PostgreSQL: postgresql+psycopg://langchain:langchain@localhost:6024/langchain
# SQL Server: Uses LocalDB by default
```

## Usage

### Starting the Server

```bash
python main.py
```

The API will be available at `http://127.0.0.1:8000`

### API Documentation

Once running, visit `http://127.0.0.1:8000/docs` for interactive API documentation (Swagger UI).

## API Endpoints

### 1. Health Check

```http
GET /
```

Returns a simple greeting to verify the API is running.

**Response:**

```json
{
  "Hello": "World"
}
```

### 2. Chat with AI Assistant

```http
POST /chatbot-ai
Content-Type: application/json

{
  "query": "What products does N-PAX offer?",
  "id": "user-session-123"
}
```

**Parameters:**

- `query` (string): The user's question
- `id` (string): Session ID to maintain conversation context

**Response:**

```json
"N-PAX offers various IT solutions including software development, system integration, and technical consulting services..."
```

### 3. Ingest New Document

```http
POST /newDocument?id=1
```

**Parameters:**

- `id` (int): Document ID from the database

**Description:** Processes a PDF document from the database, creates embeddings, and stores them in the vector database.

**Response:**

```json
"Successfully added the document"
```

### 4. Delete Document

```http
DELETE /deleteDocument?id=1
```

**Parameters:**

- `id` (int): Document ID to delete

**Description:** Removes document embeddings from the vector store.

**Response:**

```json
"Successfully deleted documents"
```

### 5. Delete Chat Session

```http
DELETE /deleteSession?id=user-session-123
```

**Parameters:**

- `id` (string): Session ID to delete

**Description:** Clears conversation history for a specific session.

**Response:**

```json
true
```

## Project Structure

```
PythonChatAssistant.Api/
├── main.py                          # FastAPI application entry point
├── src/
│   ├── agent.py                     # LangChain agent configuration
│   ├── agentTools.py                # Custom tools for document search
│   ├── embeddingService.py          # Vector embedding and storage
│   ├── databaseAccess.py            # SQL Server data access
│   ├── configurationManagement.py   # Environment configuration
│   └── queryDto.py                  # Request/response models
├── ingested-docs/                   # Temporary PDF storage
├── requirements.txt                 # Python dependencies
└── .env                            # Environment variables
```

## Agent Tools

The system includes specialized tools for different information domains:

1. **get_active_job_postings** - Retrieves current job openings
2. **search_company_profile** - Searches company history, mission, and vision
3. **search_company_management** - Searches executive and leadership information
4. **search_product_service** - Searches product and service details
5. **search_company_policy** - Searches company policies and guidelines

## Document Types

Documents must be tagged with one of these types during ingestion:

- `Company_Profile`
- `Company_Management`
- `Product_Service_Profile`
- `Policy_Profile`

## Example Usage

### Python Client Example

```python
import requests

BASE_URL = "http://127.0.0.1:8000"
session_id = "user-12345"

# Chat with the assistant
def chat(message):
    response = requests.post(
        f"{BASE_URL}/chatbot-ai",
        json={
            "query": message,
            "id": session_id
        }
    )
    return response.json()

# Example conversations
print(chat("What is N-PAX's mission?"))
print(chat("Tell me about your products"))
print(chat("Are there any job openings?"))

# Clear session when done
requests.delete(f"{BASE_URL}/deleteSession?id={session_id}")
```

### JavaScript/TypeScript Example

```typescript
const BASE_URL = "http://127.0.0.1:8000";
const sessionId = "user-12345";

async function chat(message: string): Promise<string> {
  const response = await fetch(`${BASE_URL}/chatbot-ai`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      query: message,
      id: sessionId,
    }),
  });
  return await response.json();
}

// Usage
const answer = await chat("What are N-PAX's core values?");
console.log(answer);
```

## Configuration

### Vector Store Configuration

The embedding service uses:

- **Vector Size:** 1536 (matching Azure OpenAI ada-002 dimensions)
- **Chunk Size:** 1000 characters
- **Chunk Overlap:** 100 characters
- **Similarity Search:** Top 8 results

### Agent Configuration

The agent is configured with:

- **Temperature:** 1.0 (balanced creativity)
- **Max Retries:** 1
- **Streaming:** Enabled
- **Timeout:** 20 seconds
- **Cache:** In-memory caching for repeated queries

## Performance

The system includes timing metrics for:

- Vector search operations
- Agent execution time

Example output:

```
Vector Execution time: 0.0234 seconds
Agent Execution time: 2.1543 seconds
```

## Error Handling

All endpoints include try-catch blocks with appropriate error messages. Common errors:

- Missing documents in database
- Vector store connection issues
- Azure OpenAI API timeouts
- Invalid session IDs

## CORS Configuration

By default, CORS is configured to allow requests from:

- `http://localhost:5173` (common Vite dev server port)

Modify `list_origins` in `main.py` to add additional allowed origins.

## Security Considerations

- Store API keys securely in `.env` file (never commit to version control)
- Add `.env` to `.gitignore`
- Consider implementing authentication for production use
- Use HTTPS in production environments
- Validate and sanitize user inputs
- Implement rate limiting for production deployments

## Troubleshooting

### PostgreSQL Connection Issues

Ensure PostgreSQL is running on port 6024 and pgvector extension is installed:

```bash
psql -U langchain -d langchain -c "CREATE EXTENSION IF NOT EXISTS vector;"
```

### SQL Server Connection Issues

Verify LocalDB is installed and running:

```bash
sqllocaldb info MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

### Azure OpenAI Rate Limits

If experiencing rate limits, consider:

- Reducing concurrent requests
- Implementing request queuing
- Using caching for common queries

## Dependencies

Key dependencies include:

- `fastapi` - Web framework
- `langchain` - Agent and document processing
- `langchain-openai` - Azure OpenAI integration
- `langchain-postgres` - PostgreSQL vector store
- `pyodbc` - SQL Server connectivity
- `PyPDF2` - PDF processing
- `uvicorn` - ASGI server

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is proprietary software developed for N-PAX Cebu Corporation.

## Support

For questions or issues, please contact the development team or open an issue in the repository.

## Acknowledgments

- Built with LangChain framework
- Powered by Azure OpenAI
- Uses PostgreSQL with pgvector for efficient similarity search
