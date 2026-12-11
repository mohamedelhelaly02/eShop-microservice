using AutoMapper;
using Discount.Application.Responses;
using Discount.Core.Entities;
namespace Discount.Application.Mapping;

public class DiscountMappingProfile : Profile
{
    public DiscountMappingProfile()
    {
        CreateMap<Coupon, CouponDto>();
    }
}
