using AutoMapper;
using EventBus.Messages;
using Ordering.Application.Features.Checkout;
using Ordering.Application.Features.CheckoutV2;
using Ordering.Application.Features.UpateOrder;
using Ordering.Application.Responses;
using Ordering.Core.Entities;

namespace Ordering.Application.Mappers;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, UserOrderDto>().ReverseMap();
        CreateMap<CheckoutCommand, Order>();
        CreateMap<UpdateOrderCommand, Order>();
        CreateMap<CheckoutBasketEvent, CheckoutCommand>().ReverseMap();
        CreateMap<CheckoutBasketV2Event, CheckoutV2Command>().ReverseMap();
        CreateMap<CheckoutV2Command, Order>().ReverseMap();

    }
}
