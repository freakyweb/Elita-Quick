# AGENTS.md

# Elita.Insurance.Mcp

## Purpose

Elita.Insurance.Mcp is the Model Context Protocol (MCP) Server for the Elita AI platform.

Its responsibility is exposing insurance capabilities as MCP Tools that can be consumed by AI applications.

The MCP Server is a thin layer.

It never contains business logic.

It only validates requests, calls downstream APIs, and returns structured results.

---

# Responsibilities

The MCP Server is responsible for

- Registering MCP Tools
- Validating tool input
- Calling downstream APIs
- Returning structured responses
- Handling API failures
- Logging tool execution

---

# Non Responsibilities

Never implement

- Business Logic
- SQL Queries
- Entity Framework
- Cosmos DB
- Vector Search
- Embedding Generation
- Prompt Engineering
- Conversation Memory
- AI Reasoning
- Chat Completion
- Document Chunking

These belong to other projects.

---

# Technology Stack

- .NET 8
- Model Context Protocol (MCP)
- ASP.NET Core
- HttpClient
- Microsoft.Extensions.Hosting
- Serilog

---

# Architecture

Use a single MCP Server project.

Keep the implementation simple.

Do not introduce

- Clean Architecture
- CQRS
- Repository Pattern
- Entity Framework

Use Services and Typed HttpClients.

---

# Folder Structure

```
Tools

Clients

Models

DTOs

Extensions

Program.cs

appsettings.json
```

Example

```
Tools

    PolicyTools.cs

    ClaimTools.cs

    KnowledgeTools.cs

Clients

    PolicyApiClient.cs

    ClaimApiClient.cs

    DocumentApiClient.cs

Models

DTOs
```

---

# Downstream Services

The MCP Server communicates with

```
Elita.Policy.Api

Elita.Claim.Api

Elita.Document.Api
```

Never access databases directly.

Never bypass the APIs.

---

# Tool Categories

Organize tools by domain.

Example

```
PolicyTools

ClaimTools

KnowledgeTools
```

Avoid creating one large tool class.

---

# Example Tools

Policy

```
GetPolicy

SearchPolicies

CreatePolicy

UpdatePolicyStatus
```

Claim

```
CreateClaim

GetClaim

SearchClaims

GetClaimStatus
```

Knowledge

```
SearchKnowledge

GetDocument

ListDocuments
```

Each tool should perform a single responsibility.

---

# Tool Flow

Every tool should follow the same pattern.

```
AI

↓

MCP Tool

↓

API Client

↓

Business API

↓

Response

↓

Structured JSON
```

Keep the flow simple.

---

# Tool Design

Each MCP Tool should

- Validate input
- Call one downstream API
- Map response
- Return structured JSON

Never

- Call SQL
- Call Cosmos DB
- Build prompts
- Generate answers

---

# HTTP Clients

Create typed HttpClients.

Example

```
PolicyApiClient

ClaimApiClient

DocumentApiClient
```

Never create HttpClient manually.

Use IHttpClientFactory.

Never hardcode URLs.

---

# Configuration

Use appsettings.json.

Example

```json
{
  "Apis": {
    "PolicyApi": "https://localhost:7001",
    "ClaimApi": "https://localhost:7002",
    "DocumentApi": "https://localhost:7003"
  }
}
```

Never hardcode

- URLs
- API Keys
- Secrets

---

# Response Format

Always return structured objects.

Example

```json
{
  "policyNumber": "POL-2026-000001",
  "status": "Active",
  "customerName": "John Smith"
}
```

Never return

Large paragraphs

Markdown

AI generated explanations

Reasoning

The AI model is responsible for wording.

The MCP Server is responsible for data.

---

# Validation

Validate

- Required fields
- Input formats
- Invalid identifiers

Return meaningful validation errors.

Never allow invalid requests to reach downstream APIs.

---

# Error Handling

Handle

- API unavailable
- Timeout
- Validation failure
- Not Found
- Internal Server Error

Return structured error responses.

Never expose stack traces.

---

# Logging

Log

- Tool execution started
- Tool execution completed
- API latency
- Failed API calls
- Validation failures

Never log

- Secrets
- Tokens
- API Keys

---

# Performance

Use asynchronous programming.

Use typed HttpClients.

Reuse HttpClient instances.

Avoid unnecessary API calls.

Keep tools lightweight.

---

# Security

Never store credentials.

Never expose internal exceptions.

Never trust user input.

Validate all parameters.

---

# Future Consumers

This MCP Server will primarily be consumed by

```
Elita.AI.Orchestrator
```

Future

- ChatGPT
- Claude Desktop
- VS Code MCP Clients
- Cursor
- GitHub Copilot
- Other MCP-compatible clients

Keep the implementation client-agnostic.

---

# Design Principle

The MCP Server should know

HOW to invoke business capabilities.

It should NOT know

HOW those capabilities are implemented.

Business rules belong inside

```
Elita.Policy.Api

Elita.Claim.Api

Elita.Document.Api
```

The MCP Server only exposes those capabilities as Tools.

---

# Code Generation Rules

When generating code

- Generate complete production-ready code
- Never leave TODO comments
- Never generate placeholder methods
- Use dependency injection
- Use typed HttpClients
- Keep tools small and focused
- Return strongly typed models
- Follow MCP conventions
- Follow async/await best practices
- Keep implementation readable
- Handle failures gracefully

Always optimize for simplicity, maintainability, and enterprise readiness.