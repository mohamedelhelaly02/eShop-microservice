using AutoMapper;
using Ordering.Application.Features.GetUserOrders;
using Ordering.Core.Entities;

namespace Ordering.Application.Mappers;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, UserOrderDto>().ReverseMap();
    }
}
