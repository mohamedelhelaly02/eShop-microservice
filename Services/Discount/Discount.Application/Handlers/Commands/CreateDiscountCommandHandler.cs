using AutoMapper;
using Discount.Application.Commands;
using Discount.Core.Entities;
using Discount.Core.Repository;
using Discount.Grpc.Protos;
using MediatR;

namespace Discount.Application.Handlers.Commands;

public sealed class CreateDiscountCommandHandler(
    IDiscountRepository discountRepository,
    IMapper mapper) : IRequestHandler<CreateDiscountCommand, CouponModel>
{
    public async Task<CouponModel> Handle(
        CreateDiscountCommand request, CancellationToken cancellationToken)
    {
        var coupon = mapper.Map<Coupon>(request);
        var createdDiscount = await discountRepository.CreateDiscountAsync(coupon, cancellationToken);
        return mapper.Map<CouponModel>(createdDiscount);
    }
}