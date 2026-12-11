using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetAllBrandsQuery).Assembly));

        services.AddAutoMapper(_ => { }, typeof(ProductMappingProfile).Assembly);

        return services;
    }
}
