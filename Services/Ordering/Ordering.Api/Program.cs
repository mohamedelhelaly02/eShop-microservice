using FastEndpoints;
using FastEndpoints.Swagger;
using Ordering.Api;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Data;
using Ordering.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOrderingInfrastructure(builder.Configuration);
builder.Services.AddOrderingApplication();

builder.Services.AddFastEndpoints();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.SwaggerDocument(options =>
{
    options.DocumentSettings = settings =>
    {
        settings.Title = "Ordering API";
        settings.Version = "v1";
        settings.Description = "API for creating, retrieving, updating, and deleting customer orders.";
    };
});

var app = builder.Build();

using IServiceScope scope = app.Services.CreateScope();

var orderContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

var logger = scope.ServiceProvider.GetRequiredService<ILogger<OrderContextSeed>>();

await OrderContextSeed.SeedAsync(orderContext, logger, default);

app.UseExceptionHandler();
app.UseFastEndpoints();
app.UseSwaggerGen();

app.Run();