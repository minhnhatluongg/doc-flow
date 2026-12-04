using DocFlow.Gateway.Api.Features.Documents;
using DocFlow.Gateway.Api.Infrastructure;
using DocFlow.Gateway.Api.Infrastructure.Persistence;
using DocFlow.Gateway.Api.Infrastructure.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddObjectStorage(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("postgres", tags: ["ready"])
    .AddCheck<S3HealthCheck>("s3", tags: ["ready"]);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await app.InitializeDevelopmentAsync(); // apply migrations + create bucket
}

// live  = "is the process alive?"            (no dependency checks)
// ready = "can it serve traffic right now?"  (Postgres + S3 reachable)
app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });

app.MapDocumentEndpoints();

app.Run();