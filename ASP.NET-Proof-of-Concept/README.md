🧠 N-Pax AI Chat Assistant API

A backend ASP.NET Core Web API for powering the N-Pax AI Chat Assistant.
This service integrates authentication, document ingestion, embeddings, vector search, and job-related data retrieval for the assistant.

🚀 Features
🔐 Authentication

Token generation using custom TokenGenerator logic

Secure login & user identity management

Configurable authentication options via appsettings.json

🗄️ Database Layer

EFModels for database entities

Migrations for schema updates

Repositories for CRUD & custom queries

Data folder for EF Core database context

🛠️ Modular Architecture

Controllers expose clean REST API endpoints

DTOs for predictable request/response data

Enum-based logic for clean rule definitions

bin + obj for build artifacts

📂 Project Structure Overview
/Controllers → All API endpoints (Auth, Jobs, Docs)
/Conversion → PDF/text extraction services
/Data → EF Core DB context + configuration
/Dtos → Request/response models
/EFModels → Database table models
/Enums → Application enums
/Migrations → EF Core migrations
/Repositories → Database access layer
/TokensGenerator → JWT or custom token service
Program.cs → Application entry point
NPaxAIChatAssistant.Api.sln → Solution file

🏗️ Tech Stack
Component Technology
Backend Framework ASP.NET Core Web API
ORM Entity Framework Core
Frontend (compatible) React / Vite
Deployment NSSM / IIS / Windows Services
▶️ Running the Project

1. Restore Dependencies
   dotnet restore

2. Apply Migrations
   dotnet ef database update

3. Run the API
   dotnet run

API runs on:

http://localhost:<configured-port>

🔑 Environment Variables Needed

Create your appsettings.json or environment variables with:

{
"ConnectionStrings": {
"DefaultConnection": "Host=...;Database=...;Username=...;Password=..."
},
"OpenAI": {
"ApiKey": "",
"Endpoint": "",
"EmbeddingModel": "",
"ChatModel": ""
},
"JWT": {
"Issuer": "",
"Audience": "",
"SecretKey": ""
}
}

📬 API Endpoints (Examples)
Method Endpoint Description
POST /auth/login Login & get token
POST /docs/upload Upload + embed a document
GET /jobs/active Retrieve job postings
POST /chat/query Query AI assistant
🤝 Contributing

Fork repo

Create feature branch

Open PR

📜 License

Copyright © N-Pax Cebu Corporation
All rights reserved.
