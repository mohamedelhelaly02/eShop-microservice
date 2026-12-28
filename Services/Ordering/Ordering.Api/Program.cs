using Common.Logging;
using FastEndpoints;
using FastEndpoints.Swagger;
using Ordering.Api.Extensions;
using Ordering.Api.Helpers;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Data;
using Ordering.Infrastructure.Seed;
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
        settings.Title = "Ordering API";
        settings.Version = "v1";
        settings.Description = "API for creating, retrieving, updating, and deleting customer orders.";
    };
});

var app = builder.Build();
app.MigrateDatabase<OrderDbContext>(async (context, serviceProvider) =>
{
    var logger = serviceProvider.GetRequiredService<ILogger<OrderContextSeed>>();
    await OrderContextSeed.SeedAsync(context, logger);
});
app.UseExceptionHandler();
app.UseFastEndpoints(config =>
{
    config.Versioning.Prefix = "v";
    config.Versioning.RouteTemplate = "{version}";
});
app.UseSwaggerGen();

app.Run();