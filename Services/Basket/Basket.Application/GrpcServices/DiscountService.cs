using Discount.Grpc.Protos;
using Grpc.Core;

namespace Basket.Application.GrpcServices;

public sealed class DiscountService
{
    private readonly DiscountProtoService.DiscountProtoServiceClient _discountGrpcClient;

    public DiscountService(DiscountProtoService.DiscountProtoServiceClient discountGrpcClient)
    {
        _discountGrpcClient = discountGrpcClient;
    }

    public async Task<CouponModel> GetProductDiscountAsync(string productId, CancellationToken cancellationToken)
    {
        var request = new GetDiscountRequest { ProductId = productId };
        var model = await _discountGrpcClient.GetDiscountAsync(request, new CallOptions(cancellationToken: cancellationToken));
        return model;
    }

}
