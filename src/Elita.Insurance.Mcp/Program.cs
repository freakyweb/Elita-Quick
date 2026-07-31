using Elita.Insurance.Mcp.Clients;
using ModelContextProtocol.Server;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, logger) => logger.WriteTo.Console());
builder.Services.AddHttpClient<PolicyApiClient>(client => client.BaseAddress = new Uri(builder.Configuration["Apis:PolicyApi"] ?? throw new InvalidOperationException("Policy API URL is required.")));
builder.Services.AddHttpClient<ClaimApiClient>(client => client.BaseAddress = new Uri(builder.Configuration["Apis:ClaimApi"] ?? throw new InvalidOperationException("Claim API URL is required.")));
builder.Services.AddHttpClient<DocumentApiClient>(client => client.BaseAddress = new Uri(builder.Configuration["Apis:DocumentApi"] ?? throw new InvalidOperationException("Document API URL is required.")));
builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly();
var app = builder.Build();
app.MapMcp();
app.Run();
