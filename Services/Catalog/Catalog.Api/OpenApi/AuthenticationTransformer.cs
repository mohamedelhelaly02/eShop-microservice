using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Catalog.Api.OpenApi;

public class AuthenticationTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Scheme = "bearer",
            Type = SecuritySchemeType.Http,
            Description = "Jwt Bearer Authentication",
        };

        // apply authentication to all Operations

        foreach (var path in document.Paths.Values)
        {
            if (path.Operations is not null)
            {
                foreach (var operation in path.Operations)
                {
                    operation.Value.Security ??= [];

                    operation.Value.Security.Add(new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecuritySchemeReference(
                                "Bearer",
                                document)
                        ] = []
                    });
                }
            }
        }



        return Task.CompletedTask;
    }
}
