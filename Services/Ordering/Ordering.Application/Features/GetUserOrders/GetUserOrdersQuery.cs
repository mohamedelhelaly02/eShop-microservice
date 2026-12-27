using MediatR;
using Ordering.Application.Common;
using Ordering.Application.Responses;

namespace Ordering.Application.Features.GetUserOrders;

public sealed record GetUserOrdersQuery(string Username) : IRequest<Result<IReadOnlyList<UserOrderDto>>>;
