using Carter;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Persistence.Data;
using Ordering.Infrastructure.Persistence.Seed;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddOrderingInfrastructure(builder.Configuration);
builder.Services.AddOrderingApplication();

builder.Services.AddCarter();

WebApplication app = builder.Build();

using IServiceScope scope = app.Services.CreateScope();
OrderDbContext orderContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
ILogger<OrderContextSeed> logger = scope.ServiceProvider.GetRequiredService<ILogger<OrderContextSeed>>();
await OrderContextSeed.SeedAsync(orderContext, logger, default);

app.MapOpenApi();

app.UseSwaggerUI(config => config.SwaggerEndpoint("/openapi/v1.json", "Ordering API"));

app.UseHttpsRedirection();

app.MapCarter();

app.Run();