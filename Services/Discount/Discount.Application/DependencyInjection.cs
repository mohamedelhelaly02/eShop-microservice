using Discount.Application.Handlers.Queries;
using Discount.Application.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace Discount.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddDiscountApplication(this IServiceCollection services)
    {
        services.AddMediatR(options =>
            options.RegisterServicesFromAssembly(typeof(GetDiscountQueryHandler).Assembly));

        services.AddAutoMapper(_ => { }, typeof(DiscountProfile).Assembly);

        return services;
    }
}