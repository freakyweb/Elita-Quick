# AGENTS.md
# Elita.Web
## Purpose
Elita.Web is the user interface for the Elita AI platform.
Its only responsibility is allowing users to chat with the AI and display responses.
The application should behave similarly to ChatGPT with a simple chat interface.
It does not contain business logic or AI logic.
---

# Responsibilities
The web application is responsible for
- Displaying a chat interface
- Accepting user questions
- Sending requests to Elita.AI.Orchestrator
- Displaying responses
- Showing loading indicators
- Displaying errors
- Maintaining the current chat session
---

# Non Responsibilities
Never implement
- Business Logic
- AI Logic
- Prompt Engineering
- Agent Routing
- RAG
- Vector Search
- Conversation Memory
- SQL Access
- Cosmos DB Access
- MCP
- Policy Logic
- Claim Logic
All processing belongs to backend services.
---

# Technology Stack
- .NET 8
- Blazor Server
- Razor Components
- HttpClient
- Bootstrap
Keep the UI simple.
---

# Architecture
Use a single Blazor Server project.
Do not introduce
- Clean Architecture
- CQRS
- Repository Pattern
- MediatR
- State Management Libraries
Use simple services.
---

# Folder Structure
```
Pages
Components
Services
Models
wwwroot
Program.cs
appsettings.json
```
Example
```
Pages
    Chat.razor
Components
    ChatMessage.razor
    ChatInput.razor
Services
    ChatApiService.cs
Models
    ChatRequest.cs
    ChatResponse.cs
    ChatMessage.cs
```
---

# Main Page
Create one primary page.
```
/chat
```
It should contain
- Chat history
- Input textbox
- Send button
- Loading indicator
No additional pages are required initially.
---

# User Interface
The page should resemble a simple chat application.
Example
```
+---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
+
 Hello! How can I help you today?
 User:
 Show policy POL-10001
 Assistant:
 Policy found successfully.
 Policy Number : POL-10001
 Status        : Active
 ---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---

 Type your question...
 [______________________________]
                 [ Send ]
+---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
---
+
```
Keep the design clean and minimal.
---

# Chat Flow
```
User Types Question
↓
Send Button
↓
Elita.AI.Orchestrator
↓
Receive Response
↓
Display Response
```
The web application never processes AI responses.
---

# API Communication
Communicate only with
```
Elita.AI.Orchestrator
```
Never call
- Policy API
- Claim API
- Document API
- MCP
directly.
---

# Response Handling
Display responses based on the returned content.
If response is plain text
Display the text.
Example
```
Policy created successfully.
```
If response is JSON
Display formatted JSON inside a code block.
Example
```json
{
  "policyNumber": "POL-10001",
  "status": "Active"
}
```
If response contains success information
Display a success message.
Example
```
✅ Policy created successfully.
```
If response contains an error
Display an error message.
Example
```
❌ Policy not found.
```
Do not attempt to interpret or transform the response.
Display exactly what is returned.
---

# Chat Messages
Use a simple model.
```
ChatMessage
Role
Message
Timestamp
```
Role values
```
User
Assistant
```
---

# Loading
While waiting for the response
- Disable the Send button
- Show "Thinking..."
- Prevent duplicate requests
---

# Error Handling
Handle
- API unavailable
- Timeout
- Network error
- Invalid response
Display a friendly message.
Example
```
Unable to contact AI service.
Please try again.
```
Never expose stack traces.
---

# Configuration
Use appsettings.json.
Example
```json
{
  "AiOrchestrator": {
    "BaseUrl": "https://localhost:7005"
  }
}
```
Never hardcode URLs.
---

# Logging
Log
- Request started
- Request completed
- Response time
- Errors
Never log
- Secrets
- API Keys
---

# Performance
Use asynchronous programming.
Reuse HttpClient through dependency injection.
Keep the UI responsive.
---

# Future Enhancements
Design the application so these can be added later
- Streaming responses
- Markdown rendering
- File upload
- Conversation history
- Multiple conversations
- Authentication
- Dark mode
Do not implement these now.
---

# Design Principle
The web application is a thin client.
It collects user input.
It sends requests.
It displays responses.
Nothing more.
All AI processing belongs to
```
Elita.AI.Orchestrator
```
---

# Code Generation Rules
When generating code
- Generate complete production-ready code.
- Never leave TODO comments.
- Never generate placeholder methods.
- Use dependency injection.
- Keep Razor components small.
- Use strongly typed models.
- Use async/await.
- Keep the UI clean and responsive.
- Follow Blazor best practices.
- Keep the implementation simple and easy to understand.
Always optimize for readability and learning over unnecessary complexity.