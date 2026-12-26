using MediatR;

namespace Ordering.Application.Features.GetUserOrders;

public sealed record GetUserOrdersQuery(string Username) : IRequest<IReadOnlyList<UserOrderDto>>;
