using EventBus.Messages;
using FluentValidation;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.Behaviors;
using Ordering.Application.Consumers;
using Ordering.Application.Features.Checkout;
using Ordering.Application.Features.DeleteOrder;
using Ordering.Application.Features.GetOrder;
using Ordering.Application.Features.GetPagedOrders;
using Ordering.Application.Features.GetUserOrders;
using Ordering.Application.Features.UpateOrder;
using Ordering.Application.Mappers;

namespace Ordering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>));
            options.AddOpenBehavior(typeof(UnhandledExceptionBehavior<,>));
        });

        services.AddAutoMapper(_ => { }, typeof(OrderMappingProfile).Assembly);

        services.AddTransient<IValidator<CheckoutCommand>, CheckoutValidator>();
        services.AddTransient<IValidator<UpdateOrderCommand>, UpdateOrderCommandValidator>();
        services.AddTransient<IValidator<DeleteOrderCommand>, DeleteOrderCommandValidator>();
        services.AddTransient<IValidator<GetOrderQuery>, GetOrderQueryValidator>();
        services.AddTransient<IValidator<GetPagedOrdersQuery>, GetPagedOrdersQueryValidator>();
        services.AddTransient<IValidator<GetUserOrdersQuery>, GetUserOrdersQueryValidator>();

        services.AddMassTransit(config =>
        {
            config.AddConsumer<BasketOrderCheckoutConsumer>();
            config.AddConsumer<BasketOrderCheckoutV2Consumer>();
            config.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(new Uri(configuration["EventBusSettings:HostAddress"]!));

                cfg.ReceiveEndpoint(EventBusConstants.BasketCheckoutQueueName,
                    endpoint => endpoint.ConfigureConsumer<BasketOrderCheckoutConsumer>(ctx));

                cfg.ReceiveEndpoint(EventBusConstants.BasketCheckoutQueueNameV2, endpoint =>
                    endpoint.ConfigureConsumer<BasketOrderCheckoutV2Consumer>(ctx));
            });
        });

        services.AddMassTransitHostedService();


        return services;
    }
}
