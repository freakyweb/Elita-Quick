# AGENTS.md
# Enterprise AI Insurance System
## Purpose
This repository demonstrates how to build an enterprise AI-enabled insurance platform using modern architecture and AI best practices.
The project has four goals:
1. Learn enterprise microservices architecture.
2. Learn Agentic AI architecture.
3. Learn MCP (Model Context Protocol).
4. Learn production-ready Azure deployment.
The implementation should always prefer maintainability, scalability, security, and clean architecture over shortcuts.
---

# Structure
                           User
                             │
                             ▼
                     Angular Chat UI
                             │
                             ▼
                    AI Orchestrator
                 (Semantic Kernel)
                             │
                     MCP Client
                             │
                    HTTP / SSE / STDIO
                             │
                             ▼
                 Elita.Insurance.Mcp
                             │
          ┌──────────────────┴──────────────────┐
          ▼                                     ▼
 Elita.Policy.Api                    Elita.Claim.Api
          │                                     │
          ▼                                     ▼
     SQL Server                          SQL Server

# Solution Structure
Elita.sln

src/
    Elita.Policy.Api/
    Elita.Claim.Api/
    Elita.Insurance.Mcp/
    Elita.AI.Orchestrator/
    Elita.Chat/
shared/
    Elita.Shared/
tests/
docs/
.agents/
README.md
AGENTS.md

# Technology Stack
Backend
- .NET 8
- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- Cosmos DB Emulator
- MediatR
- FluentValidation
- Serilog
Frontend
- Angular 19
AI
- Azure OpenAI
- Semantic Kernel
- MCP
- Tool Calling
Azure
- App Service
- Azure SQL
- Cosmos DB
- Azure Service Bus
- Azure Key Vault
- Application Insights
- Azure Monitor
Infrastructure
- Bicep
Testing
- xUnit
- FluentAssertions
- Moq
---

# Solution Structure
src
    Elita.Policy.Api
        Controllers
        Services
        Repository
        Database
    Elita.Claim.Api
        Controllers
        Services
        Repository
    Elita.Insurance.Mcp
        Tools
            PolicyTools
            ClaimTools
        Clients
            PolicyApiClient
            ClaimApiClient
    Elita.AI.Orchestrator
        Agents
        Plugins
        Prompts
        Services
        Memory
        Configuration
        Chat
---

# High Level Architecture
User
↓
Angular Chat
↓
AI Orchestrator
↓
Insurance MCP Server
↓
Policy API
↓
Claim API
↓
SQL Server / Cosmos DB
The AI must never directly access databases.
All business operations must go through existing APIs.
---

# Responsibilities
Policy API
Responsible only for policy business logic.
Claim API
Responsible only for claim processing.
Insurance MCP
Expose business capabilities as AI Tools.
Never contain business logic.
Only orchestrate API calls.
AI Orchestrator
Receive user request.
Maintain conversation history.
Allow LLM reasoning.
Invoke MCP tools.
Generate final response.
---

# MCP Guidelines
Each MCP Tool should represent a business capability.
Examples
GetPolicy
SearchPolicies
CreateClaim
Do not expose database operations directly.
Tools should call existing APIs.
Never duplicate business logic already implemented in APIs.
---

# Agent Responsibilities
Policy Agent
Expert in policy operations.
Claim Agent
Expert in claims.
Notification Agent
Expert in communication.
Agents should never directly access databases.
Agents communicate through MCP Tools.
---

# Coding Standards
Use Clean Architecture.
Use SOLID principles.
Use CQRS.
Use Dependency Injection.
Use asynchronous programming.
Avoid static classes.
Enable nullable reference types.
Return ProblemDetails for API errors.
Use structured logging.
No duplicated code.
---

# Security
Use Entra ID authentication.
Use Managed Identity.
Never store secrets in source code.
Use Key Vault.
Validate every input.
Sanitize prompts before sending to LLM.
---

# Logging
Log
Incoming Request
Outgoing Response
Tool Invocation
Prompt
Completion
Latency
Errors
Correlation Id
---

# AI Guidelines
The LLM should never:
Call SQL directly.
Generate SQL.
Access Cosmos directly.
Call external APIs without MCP.
Always prefer MCP Tool invocation.
---

# Tool Naming
Use verbs.
Good
GetPolicy
CreateClaim
Bad
PolicyTool1
ClaimService
Execute
Run
---

# Development Rules
Always reuse existing APIs.
Never duplicate business logic.
Prefer composition.
Write unit tests.
Write XML documentation.
Follow Microsoft naming conventions.
Avoid magic strings.
Avoid hardcoded URLs.
Use configuration.
---

# Deployment
Every service should be independently deployable.
Deploy
Policy API
Claim API
Insurance MCP
AI Orchestrator
Angular
Each deployment must support Azure App Service.
---

# Documentation
Every feature must include
Architecture
Sequence Diagram
API Documentation
Tool Documentation
Deployment Notes
Unit Tests
---

# Goal
This project should resemble a production enterprise insurance platform rather than a demo application.