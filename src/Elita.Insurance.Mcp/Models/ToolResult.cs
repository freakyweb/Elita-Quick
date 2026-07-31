using System.Text.Json;
namespace Elita.Insurance.Mcp.Models;
public sealed record ToolResult(bool Success,int StatusCode,JsonElement? Data,string? Error);
