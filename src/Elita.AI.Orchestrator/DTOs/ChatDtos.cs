namespace Elita.AI.Orchestrator.DTOs;
public sealed record ChatRequest(string ConversationId,string Message); public sealed record ChatResponse(string ConversationId,string Agent,string Message,DateTimeOffset Timestamp); public sealed record ConversationEntry(string ConversationId,string UserMessage,string AssistantMessage,DateTimeOffset Timestamp,string AgentUsed);
