using Discount.Application.Commands;
using Discount.Application.Queries;
using Discount.Grpc.Protos;
using Grpc.Core;
using MediatR;

namespace Discount.Api.Services;

public sealed class DiscountService(ISender sender) : DiscountProtoService.DiscountProtoServiceBase
{
    public override async Task<CouponModel> GetDiscount(
        GetDiscountRequest request,
        ServerCallContext context)
    {
        var coupon = await sender.Send(new GetDiscountQuery(request.ProductId));
        return coupon is null ? new CouponModel { Amount = 0, Description = "No Coupon exists for this product" } : coupon;
    }

    public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        return await sender.Send(new CreateDiscountCommand(
            request.Coupon.Code,
            request.Coupon.ProductId,
            request.Coupon.ProductName,
            request.Coupon.Description,
            request.Coupon.Amount,
            request.Coupon.DiscountType));
    }

    public override async Task<UpdateDiscountResponse> UpdateDiscount(
        UpdateDiscountRequest request,
        ServerCallContext context)
    {
        var response = await sender.Send(new UpdateDiscountCommand(request.Coupon));
        return new UpdateDiscountResponse { Success = response };
    }

    public override async Task<DeleteDiscountResponse> DeleteDiscount(
        DeleteDiscountRequest request,
        ServerCallContext context)
    {
        var response = await sender.Send(new DeleteDiscountCommand(request.ProductId));
        return new DeleteDiscountResponse { Success = response };
    }
}
