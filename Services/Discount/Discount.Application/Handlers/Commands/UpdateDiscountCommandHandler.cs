using AutoMapper;
using Discount.Application.Commands;
using Discount.Core.Entities;
using Discount.Core.Repository;
using MediatR;

namespace Discount.Application.Handlers.Commands;

public sealed class UpdateDiscountCommandHandler(
    IDiscountRepository discountRepository,
    IMapper mapper) : IRequestHandler<UpdateDiscountCommand, bool>
{
    public async Task<bool> Handle(
        UpdateDiscountCommand request, CancellationToken cancellationToken)
    {
        var coupon = mapper.Map<Coupon>(request);
        return await discountRepository.UpdateDiscountAsync(coupon, cancellationToken);
    }
}
