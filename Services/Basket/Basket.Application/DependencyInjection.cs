namespace Basket.Application;

using Basket.Application.GrpcServices;
using Basket.Application.Mappers;
using Basket.Application.Queries;
using Discount.Grpc.Protos;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddBasketApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(GetBasketQuery).Assembly));

        services.AddAutoMapper(_ => { }, typeof(BasketMappingProfile).Assembly);

        services.AddScoped<DiscountService>();

        services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(
            config => config.Address = new Uri(configuration["GrpcSettings:DiscountUrl"]!));

        services.AddMassTransit(config =>
        {
            config.UsingRabbitMq((ct, cfg) => cfg.Host(new Uri(configuration["EventBusSettings:HostAddress"]!)));
        });

        services.AddMassTransitHostedService();

        return services;
    }
}
