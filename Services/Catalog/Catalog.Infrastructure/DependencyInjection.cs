using Catalog.Core.Repository;
using Catalog.Infrastructure.Data.Contexts;
using Catalog.Infrastructure.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, CatalogRepository>();
        services.AddScoped<IBrandRepository, CatalogRepository>();
        services.AddScoped<ITypeRepository, CatalogRepository>();

        services.AddScoped<ICatalogContext>(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            return new CatalogContext(configuration);
        });

        return services;
    }
}
