# AGENTS.md
# Elita Policy API - AI Coding Instructions
## Purpose
This repository contains the Policy API for the Elita Insurance platform.
The API manages insurance policies and exposes REST endpoints consumed by web applications, mobile applications, AI orchestration services, and MCP servers.
Always generate production-quality, enterprise-grade code.
---

# Technology Stack
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
---

# Folder and Projct Structure
```
Elita.Policy.Api
Controllers - PolicyController.cs
Data        - PolicyDbContext.cs
Models      - Policy.cs (PolicyId (PK), PolicyNumber, CustomerId(static), PlanId(static), DealerId(static), PolicyStatus, PolicyStartDate, PolicyEndDate, PurchaseDate, TotalPremium, CurrencyCode, PaymentStatus)
Services    - PolicyService.cs

Endpoints:  - getAllPolicies
            - getPolicybyid
            - createPolicy
            - updatePolicy
            - cancelPolicy
            - deletePolicy
```
Never create additional projects unless explicitly requested.
---

# Coding Standards
## Language
- C# 12
- Nullable Enabled
- Implicit Usings Enabled
- File Scoped Namespace
Example
```csharp
namespace Elita.Policy.Api.Controllers;
```
---

# SOLID Principles
Always follow SOLID.
Avoid God classes.
One responsibility per class.
---

# Dependency Injection
Use constructor injection only.
Never use Service Locator.
Correct
```csharp
public PolicyService(
    IPolicyRepository repository,
    ILogger<PolicyService> logger)
{
}
```
---

# Async
Database operations must always be async.
Use
- async
- await
Never use
```
.Result
.Wait()
```
---

# Entity Framework
Use EF Core.
Use Fluent API.
Never use DataAnnotations unless specifically required.
---

# Validation
Always use FluentValidation.
Never validate inside controllers.
---

# Logging
Use ILogger.
Log
- Errors
- Warnings
- Important business events
Never log
- Passwords
- Tokens
- Secrets
---

# Error Handling
Use global exception middleware.
Controllers should never use try/catch unless necessary.
Return ProblemDetails.
---

# Controllers
Controllers should only
- Receive request
- Send MediatR request
- Return response
Business logic must never exist inside controllers.
Maximum controller method length
20 lines
---

# API Response
Success
HTTP 200
Created
HTTP 201
Validation
HTTP 400
Not Found
HTTP 404
Unexpected Error
HTTP 500
---

# Swagger
Every endpoint must contain
Summary
Description
Response Codes
Example payloads when possible.
---

# Database
SQL Server
Database
ElitaPolicyDB
Main Tables
Policy and columns are PolicyId (PK), PolicyNumber, CustomerId(static), PlanId(static), DealerId(static), PolicyStatus, PolicyStartDate, PolicyEndDate, PurchaseDate, TotalPremium, CurrencyCode, PaymentStatus
---

# Policy Number Format
Generate using
POL-YYYY-000001
Example
POL-2026-000001
Never use GUIDs as public identifiers.
---

# Unit Testing
Use
xUnit
FluentAssertions
Moq
---

# Performance
Always
AsNoTracking()
For read-only queries.
Never load unnecessary navigation properties.
Use pagination.
---

# Future AI Integration
This API will later be consumed by
- AI Orchestrator
- MCP Server
- Policy Agent
- Claim Agent
Design APIs to be AI-friendly.
Responses should be deterministic.
Avoid unnecessary nested objects.
---

# Code Quality
Generate clean, readable code.
Prefer composition over inheritance.
Keep methods under 30 lines.
Keep classes focused.
Avoid duplication.
---

# When Generating Code
Always generate complete code.
Include
Namespaces
Using statements
Constructors
Interfaces
XML comments where appropriate
Dependency Injection registration
Validation
Logging
Do not leave TODO comments.
Do not generate placeholder implementations unless explicitly requested.
Always provide production-ready code.