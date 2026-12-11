using Discount.Application;
using Discount.Application.Queries;
using Discount.Infrastructure;
using MediatR;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDiscountInfrastructure(builder.Configuration);
builder.Services.AddDiscountApplication();

WebApplication app = builder.Build();
app.ApplyMigrations<Program>();

app.MapOpenApi();

app.MapGet("", () => Results.Ok("Discount API is running."));

app.MapGet("/coupon/{productId}", async (ISender sender, string productId)
    => await sender.Send(new GetDiscountQuery(productId)));

app.Run();