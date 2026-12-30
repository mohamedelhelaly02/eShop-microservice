using Common.Logging;
using FastEndpoints;
using FastEndpoints.Swagger;
using Ordering.Api.Helpers;
using Ordering.Application;
using Ordering.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddOrderingInfrastructure(builder.Configuration);
builder.Services.AddOrderingApplication(builder.Configuration);

builder.Services.AddFastEndpoints();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.SwaggerDocument(options =>
{
    options.MaxEndpointVersion = 1;

    options.DocumentSettings = settings =>
    {
        settings.DocumentName = "v1";
        settings.Title = "Ordering API";
        settings.Version = "v1";
        settings.Description =
            "API for creating, retrieving, updating, and deleting customer orders v1.";
    };
});

// Swagger V2
builder.Services.SwaggerDocument(options =>
{
    options.MaxEndpointVersion = 2;

    options.DocumentSettings = settings =>
    {
        settings.DocumentName = "v2";
        settings.Title = "Ordering API";
        settings.Version = "v2";
        settings.Description =
            "API for creating, retrieving, updating, and deleting customer orders v2.";
    };
});

var app = builder.Build();
app.UseExceptionHandler();

app.UseFastEndpoints(config =>
{
    config.Versioning.Prefix = "v";
    config.Versioning.RouteTemplate = "{version}";
});

app.UseSwaggerGen(options =>
{
    options.Path = "/swagger/{documentName}/swagger.json";
});

app.Run();