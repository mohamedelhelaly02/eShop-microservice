namespace Basket.Application;

using Basket.Application.Mappers;
using Basket.Application.Queries;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddBasketApplication(this IServiceCollection services)
    {
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(GetBasketQuery).Assembly));

        services.AddAutoMapper(_ => { }, typeof(BasketMappingProfile).Assembly);

        return services;
    }
}
