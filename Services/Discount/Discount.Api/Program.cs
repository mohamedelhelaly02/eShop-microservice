using Common.Logging;
using Discount.Api.Services;
using Discount.Application;
using Discount.Infrastructure;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddDiscountInfrastructure(builder.Configuration);
builder.Services.AddDiscountApplication();
builder.Services.AddGrpc();

WebApplication app = builder.Build();
app.ApplyMigrations<Program>();
app.MapGrpcService<DiscountService>();
app.MapGet("/", () => Results.Ok("Communication with Grpc endpoints must made from grpc client."));
app.Run();