using Asp.Versioning;
using Basket.Application;
using Basket.Infrastructure;
using Common.Logging;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddBasketApplication(builder.Configuration);
builder.Services.AddBasketInfrastructure(builder.Configuration);

builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("v"),
        new HeaderApiVersionReader("X-Version"),
        new MediaTypeApiVersionReader("ver"),
        new UrlSegmentApiVersionReader()
    );
}).AddMvc();

WebApplication app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Basket API"));

app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok("Basket API is running."));

app.Run();
