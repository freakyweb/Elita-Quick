using System.Text.Json.Serialization;
namespace Elita.Document.Api.Models;
public sealed class KnowledgeChunk { [JsonPropertyName("id")] public string Id {get;set;}=Guid.NewGuid().ToString(); public string DocumentId {get;set;}=null!; public string DocumentName {get;set;}=null!; public int ChunkNumber {get;set;} public string Content {get;set;}=null!; public float[] Embedding {get;set;}=[]; public string Category {get;set;}="General"; public string[] Tags {get;set;}=[]; public DateTimeOffset CreatedOn {get;set;}=DateTimeOffset.UtcNow; }
