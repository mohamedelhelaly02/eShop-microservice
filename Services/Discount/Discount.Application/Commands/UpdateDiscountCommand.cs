using Discount.Grpc.Protos;
using MediatR;

namespace Discount.Application.Commands;

public sealed record UpdateDiscountCommand(CouponModel Coupon) : IRequest<bool>;