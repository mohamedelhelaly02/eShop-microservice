using MediatR;
using Ordering.Application.DTO;

namespace Ordering.Application.Features.GetUserOrders;

public sealed record GetUserOrdersQuery(string Username) : IRequest<IReadOnlyList<UserOrderDto>>;
