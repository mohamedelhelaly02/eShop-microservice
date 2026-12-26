using Carter;
using Ordering.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddOrderInfrastructure(builder.Configuration);

builder.Services.AddCarter();

var app = builder.Build();

app.MapOpenApi();

app.UseSwaggerUI(config => config.SwaggerEndpoint("/openapi/v1.json", "Ordering API"));

app.UseHttpsRedirection();

app.MapCarter();

app.Run();