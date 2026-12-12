using Discount.Grpc.Protos;
using MediatR;

namespace Discount.Application.Commands;

public sealed record CreateDiscountCommand(
    string Code,
    string ProductId,
    string ProductName,
    string? Description,
    double Amount,
    DiscountType DiscountType
) : IRequest<CouponModel>;