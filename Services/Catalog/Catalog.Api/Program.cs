using Asp.Versioning;
using Catalog.Application;
using Catalog.Infrastructure;
using OpenApiUi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure();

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
app.UseOpenApiUi(config => config.OpenApiSpecPath = "/openapi/v1.json");

app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Ok("Catalog API is running."));

app.Run();
