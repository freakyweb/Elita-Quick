namespace Elita.Web.Models;
public sealed record ChatRequest(string ConversationId,string Message); public sealed record ChatResponse(string ConversationId,string Agent,string Message,DateTimeOffset Timestamp); public sealed record ChatMessage(string Role,string Message,DateTimeOffset Timestamp);
