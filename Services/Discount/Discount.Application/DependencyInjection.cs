using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Discount.Application.Queries;
using Discount.Application.Mapping;

namespace Discount.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddDiscountApplication(this IServiceCollection services)
    {
        services.AddMediatR(options =>
            options.RegisterServicesFromAssembly(typeof(GetDiscountQuery).Assembly));

        services.AddAutoMapper(_ => { }, typeof(DiscountMappingProfile).Assembly);

        return services;
    }
}