using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.Behaviors;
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
    public static IServiceCollection AddOrderingApplication(this IServiceCollection services)
    {
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddAutoMapper(_ => { }, typeof(OrderMappingProfile).Assembly);

        services.AddTransient<IValidator<CheckoutCommand>, CheckoutCommandValidator>();
        services.AddTransient<IValidator<UpdateOrderCommand>, UpdateOrderCommandValidator>();
        services.AddTransient<IValidator<DeleteOrderCommand>, DeleteOrderCommandValidator>();
        services.AddTransient<IValidator<GetOrderQuery>, GetOrderQueryValidator>();
        services.AddTransient<IValidator<GetPagedOrdersQuery>, GetPagedOrdersQueryValidator>();
        services.AddTransient<IValidator<GetUserOrdersQuery>, GetUserOrdersQueryValidator>();

        return services;
    }
}
