using Elita.Claim.Api.Data;
using Elita.Claim.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ClaimDatabase")
    ?? throw new InvalidOperationException("The ClaimDatabase connection string is not configured.");
var policyApiUrl = builder.Configuration["PolicyApi:BaseUrl"]
    ?? throw new InvalidOperationException("The PolicyApi base URL is not configured.");

builder.Services.AddDbContext<ClaimDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddHttpClient<IPolicyLookupClient, PolicyLookupClient>(client => client.BaseAddress = new Uri(policyApiUrl));
builder.Services.AddScoped<IClaimService, ClaimService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler(exceptionApp => exceptionApp.Run(async context =>
{
    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    if (exception is ValidationException validationException)
    {
        var errors = validationException.Errors.GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(error => error.ErrorMessage).ToArray());
        await Results.ValidationProblem(errors, extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier })
            .ExecuteAsync(context);
        return;
    }

    context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("UnhandledException")
        .LogError(exception, "Unhandled request error. TraceId: {TraceId}", context.TraceIdentifier);
    await Results.Problem(statusCode: StatusCodes.Status500InternalServerError, title: "An unexpected error occurred.",
        extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier }).ExecuteAsync(context);
}));

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
