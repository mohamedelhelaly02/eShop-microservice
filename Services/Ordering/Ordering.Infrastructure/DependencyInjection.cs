using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Core.Repository;
using Ordering.Infrastructure.Data;
using Ordering.Infrastructure.Repository;

namespace Ordering.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped(typeof(IAsyncRepository<>), typeof(AsyncRepository<>));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddDbContext<OrderDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("OrdersDb"),
            options => options.EnableRetryOnFailure()));

        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}
