using Microsoft.Azure.Cosmos;
namespace Elita.Document.Api.Data;
public sealed class CosmosDbContext(IConfiguration config) { private readonly CosmosClient _client=new(config["CosmosDb:ConnectionString"]??throw new InvalidOperationException("Cosmos connection string is missing.")); public async Task<Container> GetContainerAsync(){var db=await _client.CreateDatabaseIfNotExistsAsync(config["CosmosDb:Database"]!);return (await db.Database.CreateContainerIfNotExistsAsync(config["CosmosDb:Container"]!,"/category")).Container;} }
