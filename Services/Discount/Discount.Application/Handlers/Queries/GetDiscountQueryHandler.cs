using MediatR;
using Discount.Application.Queries;
using Discount.Application.Responses;
using Discount.Core.Repository;
using AutoMapper;

namespace Discount.Application.Handlers.Queries;

public sealed class GetDiscountQueryHandler(
    IMapper mapper,
    IDiscountRepository discountRepository) : IRequestHandler<GetDiscountQuery, CouponDto>
{
    public async Task<CouponDto> Handle(GetDiscountQuery request, CancellationToken cancellationToken)
    {
        var discount = await discountRepository.GetDiscountAsync(request.ProductId, cancellationToken);

        if (discount is null)
            return new CouponDto { Amount = 0 };

        return mapper.Map<CouponDto>(discount);
    }
}
