using Elita.Knowledge.Loader;

using Elita.Knowledge.Loader.Clients;
using Elita.Knowledge.Loader.Services;
using Elita.Knowledge.Loader.Workers;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.Configure<KnowledgeLoaderOptions>(builder.Configuration.GetSection("KnowledgeLoader"));
builder.Services.AddHttpClient<DocumentApiClient>(client => client.BaseAddress = new Uri(builder.Configuration["DocumentApi:BaseUrl"]
    ?? throw new InvalidOperationException("DocumentApi:BaseUrl is required.")));
builder.Services.AddSingleton<FolderScannerService>();
builder.Services.AddSingleton<FileUploadService>();
builder.Services.AddHostedService<KnowledgeLoaderWorker>();
builder.Services.AddSerilog(configureLogger => configureLogger.WriteTo.Console());
await builder.Build().RunAsync();
