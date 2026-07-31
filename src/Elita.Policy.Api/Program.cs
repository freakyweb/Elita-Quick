using Elita.Policy.Api.Data;
using Elita.Policy.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PolicyDatabase")
    ?? throw new InvalidOperationException("The PolicyDatabase connection string is not configured.");

builder.Services.AddDbContext<PolicyDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IPolicyService, PolicyService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler(exceptionApp => exceptionApp.Run(async context =>
{
    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("UnhandledException");
    if (exception is ValidationException validationException)
    {
        var errors = validationException.Errors.GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(error => error.ErrorMessage).ToArray());
        await Results.ValidationProblem(errors, extensions: new Dictionary<string, object?>
        {
            ["traceId"] = context.TraceIdentifier
        }).ExecuteAsync(context);
        return;
    }

    logger.LogError(exception, "Unhandled request error. TraceId: {TraceId}", context.TraceIdentifier);
    await Results.Problem(statusCode: StatusCodes.Status500InternalServerError,
        title: "An unexpected error occurred.", extensions: new Dictionary<string, object?>
        {
            ["traceId"] = context.TraceIdentifier
        }).ExecuteAsync(context);
}));

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
