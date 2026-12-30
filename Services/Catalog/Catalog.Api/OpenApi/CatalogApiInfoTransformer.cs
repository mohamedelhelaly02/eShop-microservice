using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Catalog.Api.OpenApi;

public class CatalogApiInfoTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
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

        return Task.CompletedTask;
    }
}
