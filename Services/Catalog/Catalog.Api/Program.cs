using Asp.Versioning;
using Catalog.Api.OpenApi;
using Catalog.Application;
using Catalog.Infrastructure;
using Common.Logging;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddControllers();

builder.Services.AddOpenApi("v1", options =>
{
    options.ShouldInclude = description => description.GroupName == "v1";
    options.AddDocumentTransformer<CatalogApiInfoTransformer>();
});

builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure();
builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Version"),
        new MediaTypeApiVersionReader("ver"),
        new UrlSegmentApiVersionReader()
    );
})
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

WebApplication app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(config =>
{
    config.SwaggerEndpoint("/openapi/v1.json", "Catalog API v1");
});

app.MapControllers();
app.MapGet("/", () => Results.Ok("Catalog API is running."));

app.Run();
