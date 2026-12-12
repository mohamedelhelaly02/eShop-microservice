using AutoMapper;
using Discount.Application.Queries;
using Discount.Core.Repository;
using Discount.Grpc.Protos;
using Grpc.Core;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Discount.Application.Handlers.Queries;

public sealed class GetDiscountQueryHandler(
    IDiscountRepository discountRepository,
    ILogger<GetDiscountQueryHandler> logger,
    IMapper mapper) : IRequestHandler<GetDiscountQuery, CouponModel>
{
    public async Task<CouponModel> Handle(
        GetDiscountQuery request, CancellationToken cancellationToken)
    {
        var coupon = await discountRepository.GetDiscountAsync(request.ProductId, cancellationToken)
                ?? throw new RpcException(new Status(StatusCode.NotFound, $"Discount for product '{request.ProductId}' is not found."));

        logger.LogInformation($"Coupon for the product '{request.ProductId}' is fetched");

        return mapper.Map<CouponModel>(coupon);
    }
}
