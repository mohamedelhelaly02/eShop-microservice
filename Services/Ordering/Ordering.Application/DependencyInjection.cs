using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.Features.GetUserOrders;
using Ordering.Application.Mappers;

namespace Ordering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingApplication(this IServiceCollection services)
    {
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(GetUserOrdersQuery).Assembly));

        services.AddAutoMapper(_ => { }, typeof(OrderMappingProfile).Assembly);

        return services;
    }
}
