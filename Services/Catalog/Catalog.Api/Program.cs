using Asp.Versioning;
using Catalog.Application;
using Catalog.Infrastructure;
using Common.Logging;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new()
        {
            Title = "Catalog API",
            Version = "v1",
            Description = """
                Catalog Microservice API.

                Provides product management, searching,
                filtering, sorting, and pagination.
            """,
            Contact = new() { Email = "mo.elhelaly02@gmail.com", Name = "Mohamed Ehab" }
        };

        // document.Components ??= new OpenApiComponents();

        // document.Components.SecuritySchemes ??=
        //     new Dictionary<string, IOpenApiSecurityScheme>();

        // document.Components.SecuritySchemes["Bearer"] =
        //     new OpenApiSecurityScheme
        //     {
        //         Type = SecuritySchemeType.Http,
        //         Scheme = "bearer",
        //         BearerFormat = "JWT",
        //         Description = "Enter your JWT Access Token."
        //     };

        // foreach (var path in document.Paths.Values)
        // {
        //     foreach (var operation in path.Operations!.Values)
        //     {
        //         operation.Security ??= [];

        //         operation.Security.Add(
        //             new OpenApiSecurityRequirement
        //             {
        //                 [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        //             });
        //     }
        // }

        return Task.CompletedTask;
    })
);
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
app.UseSwaggerUI(config => config.SwaggerEndpoint("/openapi/v1.json", "Catalog API"));

app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Ok("Catalog API is running."));

app.Run();
