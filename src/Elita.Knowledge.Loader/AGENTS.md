# AGENTS.md

# Elita.Knowledge.Loader

## Purpose

Elita.Knowledge.Loader is responsible for importing insurance knowledge into the Elita AI platform.

Its only responsibility is discovering documents and sending them to Elita.Document.Api for processing.

This project is an ingestion service.

It does not perform AI operations.

---

# Responsibilities

The loader is responsible for

- Scanning configured folders
- Detecting new documents
- Reading supported files
- Uploading files to Elita.Document.Api
- Retrying failed uploads
- Logging ingestion progress
- Maintaining processing status

---

# Non Responsibilities

Never implement

- Chunking
- Embedding generation
- Azure OpenAI calls
- Cosmos DB access
- Vector Search
- Semantic Search
- Chat
- Prompt Engineering
- Conversation Memory
- Policy APIs
- Claim APIs
- MCP
- AI Orchestration

These belong to other services.

---

# Technology Stack

- .NET 8
- Worker Service
- HttpClient
- BackgroundService
- Microsoft.Extensions.Hosting
- Serilog
- Swagger is NOT required

---

# Architecture

Use a single Worker Service project.

Do not introduce

- Clean Architecture
- CQRS
- Repository Pattern
- MediatR

Keep the implementation simple.

Use Services where appropriate.

---

# Folder Structure

```
Services

Workers

Clients

Models

DTOs

Extensions

Program.cs

appsettings.json
```

Example

```
Workers
    KnowledgeLoaderWorker.cs

Services
    FolderScannerService.cs
    FileUploadService.cs
    RetryService.cs

Clients
    DocumentApiClient.cs

Models
    KnowledgeFile.cs
```

---

# Processing Flow

```
Knowledge Folder

        ↓

Folder Scanner

        ↓

Knowledge Loader

        ↓

HTTP Upload

        ↓

Elita.Document.Api

        ↓

Processing Completed
```

The loader never performs document processing.

---

# Supported File Types

Initially support

- PDF
- DOCX
- TXT
- Markdown

Design the implementation so additional file types can be added easily.

---

# Configuration

Use appsettings.json.

Example

```json
{
  "KnowledgeLoader": {
    "FolderPath": "C:\\Knowledge",
    "ScanIntervalSeconds": 30
  },

  "DocumentApi": {
    "BaseUrl": "https://localhost:7001"
  }
}
```

Never hardcode

- Folder paths
- URLs
- Secrets

---

# Services

Create focused services.

Example

```
FolderScannerService

FileUploadService

RetryService

KnowledgeFileService
```

HTTP communication belongs inside

```
DocumentApiClient
```

---

# Worker

Create one Background Worker.

Example

```
KnowledgeLoaderWorker
```

Responsibilities

- Scan configured folder
- Detect new files
- Upload files
- Retry failures
- Wait for next scan

---

# File Processing

Only upload supported files.

Ignore unsupported extensions.

Skip already processed files.

Avoid duplicate uploads.

Use checksums or file metadata when appropriate.

---

# Upload

Use multipart/form-data.

The loader should upload the original file.

Never modify file contents.

Never extract text.

Never split documents.

---

# Retry Policy

Retry transient failures.

Recommended

- 3 retry attempts
- Exponential backoff

Log every retry.

Do not retry validation errors.

---

# Logging

Log

- File discovered
- Upload started
- Upload completed
- Upload failed
- Retry started
- Retry completed
- Scan completed

Never log

- File contents
- Secrets
- API Keys

---

# Error Handling

Handle

- Missing folders
- Locked files
- Network failures
- API unavailable
- Invalid files

Continue processing remaining files.

Never terminate the worker because one file failed.

---

# Performance

Process multiple files asynchronously where appropriate.

Avoid loading extremely large files entirely into memory.

Dispose streams correctly.

Keep memory usage low.

---

# Future Sources

Initially support

- Local Folder

Future

- Azure Blob Storage
- GitHub Repository
- SharePoint
- OneDrive
- Azure Files

Design the implementation so new sources can be added with minimal changes.

---

# Consumers

This project communicates only with

```
Elita.Document.Api
```

Never communicate directly with

- Cosmos DB
- Azure OpenAI
- Policy API
- Claim API
- AI Orchestrator
- MCP

---

# Design Principle

Keep the loader as a thin ingestion service.

Responsibilities end after successfully uploading files.

All document processing belongs to

```
Elita.Document.Api
```

---

# Code Generation Rules

When generating code

- Generate complete production-ready code
- Never leave TODO comments
- Never generate placeholder methods
- Use dependency injection
- Use IHttpClientFactory
- Keep services focused
- Keep worker lightweight
- Follow async/await best practices
- Return meaningful results from services
- Handle failures gracefully
- Follow REST conventions when calling Document API

Always optimize for readability, maintainability, and simplicity.