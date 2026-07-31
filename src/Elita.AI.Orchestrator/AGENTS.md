# AGENTS.md
# Elita.AI.Orchestrator
## Purpose
Elita.AI.Orchestrator is the AI Brain of the Elita platform.
It coordinates Large Language Models (LLMs), AI Agents, Retrieval-Augmented Generation (RAG), Conversation Memory, and MCP Tools to answer insurance-related questions.
This service does not contain business logic.
It orchestrates existing services to generate intelligent responses.
---

# Responsibilities
The AI Orchestrator is responsible for
- Chat Completion
- Prompt Engineering
- AI Agent Routing
- Tool Calling
- MCP Client Integration
- RAG
- Conversation Memory
- Context Building
- Response Generation
- AI Observability
---

# Non Responsibilities
Never implement
- Policy CRUD
- Claim CRUD
- SQL Queries
- Entity Framework
- Business Rules
- Document Chunking
- Embedding Generation
- Vector Storage
- Cosmos DB Vector Search
- File Upload
These belong to other services.
---

# Technology Stack
- .NET 8
- ASP.NET Core Web API
- Azure OpenAI
- Microsoft.Extensions.AI
- Semantic Kernel (when required)
- Azure Cosmos DB (Conversation Memory)
- HttpClient
- Serilog
- Swagger
---

# Architecture
Keep the project simple.
Use a single Web API project.
Do not introduce
- Clean Architecture
- CQRS
- Repository Pattern
- MediatR
Use Services where appropriate.
---

# Folder Structure
```
Controllers
Agents
Services
Prompts
Memory
Clients
Models
DTOs
Extensions
Program.cs
appsettings.json
```
Example
```
Controllers
    ChatController.cs
Agents
    PolicyAgent.cs
    ClaimAgent.cs
    KnowledgeAgent.cs
Services
    ChatService.cs
    AgentRouter.cs
    PromptService.cs
    RagService.cs
    MemoryService.cs
    McpClientService.cs
Clients
    OpenAiClient.cs
    InsuranceMcpClient.cs
Memory
    CosmosConversationStore.cs
```
---

# Controllers
Use a single controller.
```
ChatController
```
Example endpoints
```
POST /chat
POST /chat/stream
POST /chat/reset-memory
GET  /chat/history/{conversationId}
```
Controllers should remain thin.
Business logic belongs inside services.
---

# AI Processing Flow
Every request should follow this flow.
```
User Question
↓
Load Conversation Memory
↓
Build Context
↓
Determine Agent
↓
Retrieve Knowledge (if required)
↓
Call MCP Tool (if required)
↓
Generate Final Prompt
↓
Azure OpenAI
↓
Return Response
↓
Save Conversation
```
Never bypass the orchestration pipeline.
---

# AI Agents
Create focused agents.
Example
```
PolicyAgent
ClaimAgent
KnowledgeAgent
GeneralAgent
```
Each agent has one responsibility.
Avoid creating one large agent.
---

# Agent Routing
Use AgentRouter to determine which agent should process the request.
Example
```
Policy Questions
↓
PolicyAgent
---
---
---
---
---
---
---
--
Claim Questions
↓
ClaimAgent
---
---
---
---
---
---
---
--
Coverage Questions
↓
KnowledgeAgent
---
---
---
---
---
---
---
--
Unknown
↓
GeneralAgent
```
Routing should be deterministic and easy to understand.
---

# Prompt Management
Never hardcode prompts.
Store prompts under
```
Prompts/
```
Examples
```
PolicyPrompt.txt
ClaimPrompt.txt
KnowledgePrompt.txt
GeneralPrompt.txt
```
Prompts should be loaded from files.
---

# RAG
When knowledge retrieval is required
```
User Question
↓
Document API
↓
Relevant Chunks
↓
Prompt Context
↓
Azure OpenAI
↓
Answer
```
The AI Orchestrator never performs vector search directly.
---

# MCP Integration
Business operations should use MCP.
Flow
```
AI
↓
MCP Client
↓
Elita.Insurance.Mcp
↓
Policy API
↓
Claim API
↓
Document API
```
Never call SQL directly.
Never duplicate business logic.
---

# Conversation Memory
Store conversation history in Azure Cosmos DB.
Development
- Cosmos DB Emulator
Production
- Azure Cosmos DB
Conversation history should contain
```
ConversationId
UserMessage
AssistantMessage
Timestamp
AgentUsed
```
Conversation memory is separate from vector search.
Never mix the two.
---

# Context Building
Before calling the LLM
Collect
- User Question
- Conversation History
- Relevant Knowledge Chunks
- MCP Results
- System Prompt
Build a single prompt.
Only then call Azure OpenAI.
---

# OpenAI
Use Azure OpenAI.
Configuration
```json
{
  "AzureOpenAI": {
    "Endpoint": "",
    "ApiKey": "",
    "ChatDeployment": "gpt-5",
    "EmbeddingDeployment": "text-embedding-3-small"
  }
}
```
Never hardcode
- Deployment names
- API Keys
- Endpoints
---

# Streaming
Support streaming responses.
Expose
```
POST /chat/stream
```
Use streaming whenever requested.
---

# Logging
Log
- Incoming request
- Selected agent
- Prompt execution
- MCP execution
- RAG execution
- Token usage
- Response time
Never log
- API Keys
- Secrets
- Full conversation history
- Sensitive customer information
---

# Error Handling
Handle
- OpenAI unavailable
- MCP unavailable
- Document API unavailable
- Timeout
- Invalid request
Return meaningful errors.
Never expose stack traces.
---

# Performance
Use asynchronous programming.
Reuse HttpClient.
Limit conversation history.
Limit retrieved knowledge chunks.
Avoid unnecessary LLM calls.
---

# Security
Never expose secrets.
Validate user input.
Sanitize prompt content.
Never trust external responses.
---

# Future Enhancements
Design for future support of
- Multiple LLM providers
- Multi-Agent Collaboration
- Planner Agents
- Reflection Agents
- Human Approval
- Function Calling
- Agent-to-Agent Communication
- Azure AI Foundry
- Semantic Caching
Avoid tightly coupling the implementation to one provider.
---

# Consumers
This service is the primary entry point for AI clients.
Examples
- Angular Web Application
- Mobile Application
- Teams Bot
- Copilot
- ChatGPT Custom GPT
- Future AI Clients
Keep the API client-agnostic.
---

# Design Principle
The AI Orchestrator should know
WHO can answer a question.
It should never know
HOW the answer is stored.
Business data comes from
```
Elita.Policy.Api
Elita.Claim.Api
```
Knowledge comes from
```
Elita.Document.Api
```
Business tools come from
```
Elita.Insurance.Mcp
```
Conversation history comes from
```
Azure Cosmos DB
```
The AI Orchestrator combines all of these into a single intelligent response.
---

# Code Generation Rules
When generating code
- Generate complete production-ready code.
- Never leave TODO comments.
- Never generate placeholder methods.
- Use dependency injection.
- Keep controllers thin.
- Keep services focused.
- Prefer composition over inheritance.
- Use strongly typed DTOs.
- Follow async/await best practices.
- Handle failures gracefully.
- Keep code readable and maintainable.
- Optimize for clarity over unnecessary abstraction.
Always generate code that is simple enough to understand while following enterprise engineering practices.