using Microsoft.OpenApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new OpenApiInfo()
        {
            Title = "Catalog API",
            Version = "v1",
            Description = """
                Catalog Microservice API.

                Provides product management, searching,
                filtering, sorting, and pagination.
            """,
            Contact = new() { Email = "mo.elhelaly02@gmail.com", Name = "Mohamed Ehab" }
        }
        ;

        return Task.CompletedTask;
    }));

WebApplication app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Basket API"));

app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok("Basket API is running."));

app.Run();
