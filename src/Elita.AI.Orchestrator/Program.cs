using Elita.AI.Orchestrator.Memory; using Elita.AI.Orchestrator.Services; using Serilog;
var builder = WebApplication.CreateBuilder(args); builder.Host.UseSerilog((_,_,log)=>log.WriteTo.Console());
builder.Services.AddSingleton<CosmosConversationStore>(); builder.Services.AddSingleton<AgentRouter>(); builder.Services.AddSingleton<PromptService>();
builder.Services.AddHttpClient<RagService>(); builder.Services.AddHttpClient<McpClientService>(); builder.Services.AddHttpClient<OpenAiClient>(); builder.Services.AddScoped<ChatService>();
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler(x=>x.Run(async c=>await Results.Problem(statusCode:500,title:"An unexpected error occurred.").ExecuteAsync(c))); app.UseSwagger(); app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
