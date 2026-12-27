using MediatR;
using Ordering.Application.Common;
using Ordering.Application.Responses;

namespace Ordering.Application.Features.GetOrder;

public sealed record GetOrderQuery(int Id) : IRequest<Result<UserOrderDto>>;
