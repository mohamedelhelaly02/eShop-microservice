using Discount.Application.Responses;
using MediatR;

namespace Discount.Application.Queries;

public sealed record GetDiscountQuery(string ProductId) : IRequest<CouponDto>;