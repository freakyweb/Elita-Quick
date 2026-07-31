using Elita.Document.Api.Data;
using Elita.Document.Api.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ChunkingOptions>(builder.Configuration.GetSection("Chunking"));
builder.Services.AddSingleton<CosmosDbContext>(); builder.Services.AddHttpClient<EmbeddingService>();
builder.Services.AddScoped<ChunkingService>(); builder.Services.AddScoped<VectorSearchService>(); builder.Services.AddScoped<DocumentService>();
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler(error => error.Run(async context => await Results.Problem(statusCode: 500, title: "An unexpected error occurred.").ExecuteAsync(context)));
app.UseSwagger(); app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
