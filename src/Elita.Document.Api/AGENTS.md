# AGENTS.md

# Elita.Document.Api

## Purpose

Elita.Document.Api is the Knowledge Service for the Elita AI platform.

Its sole responsibility is managing insurance knowledge.

This service stores, indexes, and searches knowledge documents using Azure Cosmos DB Vector Search.

It is **NOT** responsible for AI conversations, prompt engineering, chat completion, or business workflows.

---

# Responsibilities

This service is responsible for:

- Uploading knowledge documents
- Reading PDF, DOCX, Markdown and Text files
- Extracting document text
- Splitting documents into chunks
- Generating embeddings
- Storing vectors in Azure Cosmos DB
- Performing semantic vector search
- Returning relevant knowledge chunks

---

# Non Responsibilities

Never implement:

- Chat
- AI Conversations
- Prompt Engineering
- OpenAI Chat Completion
- Conversation Memory
- Policy CRUD
- Claim CRUD
- Business Logic
- Authentication
- Authorization
- MCP Server

These belong to other projects.

---

# Technology Stack

- .NET 8
- ASP.NET Core Web API
- Azure Cosmos DB for NoSQL
- Azure Cosmos DB Vector Search
- Azure Cosmos DB Emulator (Local Development)
- Azure OpenAI Embeddings
- Swagger

---

# Architecture

Keep the project simple.

Use a single Web API project.

Do not introduce Clean Architecture.

Do not introduce CQRS.

Do not introduce Repository Pattern.

Use Services where appropriate.

---

# Folder Structure

```
Controllers

Services

Models

DTOs

Data

Extensions

Program.cs

appsettings.json
```

Example

```
Controllers
    DocumentController.cs

Services
    DocumentService.cs
    ChunkingService.cs
    EmbeddingService.cs
    VectorSearchService.cs

Models
    KnowledgeDocument.cs
    KnowledgeChunk.cs

Data
    CosmosDbContext.cs
```

---

# Controllers

Use only one controller.

```
DocumentController
```

Do not create multiple controllers.

---

# Endpoints

Provide endpoints similar to the following.

```
POST    /documents/upload

POST    /documents/index

POST    /documents/search

GET     /documents

GET     /documents/{id}

DELETE  /documents/{id}
```

Responses should always be JSON.

---

# Knowledge Model

Use the following models.

KnowledgeDocument

```
Id

FileName

ContentType

Category

UploadedOn

Status
```

KnowledgeChunk

```
Id

DocumentId

DocumentName

ChunkNumber

Content

Embedding

Category

Tags

CreatedOn
```

Each chunk represents one searchable unit.

Never store an entire document as one vector.

---

# Chunking

Documents must be divided into chunks.

Default values

- Chunk Size = 1000 characters
- Overlap = 200 characters

Make these configurable.

Avoid splitting words whenever possible.

---

# Embeddings

Use Azure OpenAI Embeddings.

Default model

```
text-embedding-3-small
```

Embedding deployment name must come from configuration.

Never hardcode deployment names.

Encapsulate embedding generation inside

```
EmbeddingService
```

---

# Vector Store

Use Azure Cosmos DB Vector Search.

Development

- Azure Cosmos DB Emulator

Production

- Azure Cosmos DB

Do not introduce

- Pinecone
- Qdrant
- Weaviate
- Azure AI Search
- PostgreSQL pgvector

unless explicitly requested.

Encapsulate Cosmos DB logic inside

```
VectorSearchService
```

---

# Cosmos Storage

Store every chunk as a separate Cosmos DB document.

Example

```
KnowledgeChunk

Id

DocumentId

DocumentName

ChunkNumber

Content

Embedding

Category

Tags

CreatedOn
```

Embedding should contain the vector generated from Azure OpenAI.

---

# Search Flow

The service performs only semantic search.

Flow

```
User Query

↓

Generate Embedding

↓

Cosmos DB Vector Search

↓

Top K Matching Chunks

↓

Return Chunks
```

Never generate AI answers.

Never summarize results.

Return only the relevant chunks.

---

# Configuration

Use appsettings.json.

Example

```json
{
  "CosmosDb": {
    "Endpoint": "",
    "Key": "",
    "Database": "ElitaKnowledgeDb",
    "Container": "KnowledgeChunks"
  },

  "AzureOpenAI": {
    "Endpoint": "",
    "ApiKey": "",
    "EmbeddingDeployment": "text-embedding-3-small"
  }
}
```

Never hardcode secrets.

---

# Coding Standards

Use

- C# 12
- Nullable Reference Types
- File Scoped Namespaces
- Async/Await

Avoid

- .Result
- .Wait()

Use constructor dependency injection.

Keep methods focused and readable.

---

# Logging

Log

- Document uploaded
- Chunking completed
- Embedding generated
- Vector stored
- Vector search executed

Never log

- Document contents
- Embedding vectors
- Secrets
- API Keys

---

# Error Handling

Use global exception middleware.

Return ProblemDetails where appropriate.

Never expose stack traces.

---

# Performance

Generate embeddings once.

Do not regenerate embeddings for existing chunks.

Batch Cosmos DB writes where possible.

Limit vector search results.

Default TopK = 5.

---

# Future Consumers

This API will be called by

- Elita.AI.Orchestrator
- Elita.Insurance.Mcp

Never call those services.

Remain independent.

---

# AI Responsibility

This service is NOT an AI service.

Its responsibility ends after returning relevant knowledge chunks.

Reasoning belongs to

```
Elita.AI.Orchestrator
```

Tool execution belongs to

```
Elita.Insurance.Mcp
```

Business logic belongs to

```
Elita.Policy.Api

Elita.Claim.Api
```

Keep this service focused only on Knowledge Management.

---

# Code Generation Rules

When generating code:

- Generate complete production-ready code.
- Never leave TODO comments.
- Never generate placeholder methods.
- Use dependency injection.
- Prefer small focused services.
- Keep controllers thin.
- Keep business logic inside services.
- Generate XML documentation for public members where appropriate.
- Follow REST conventions.
- Return strongly typed DTOs.
- Keep the implementation simple and readable.

Always optimize for clarity and maintainability over unnecessary abstraction.