using AutoMapper;
using MediatR;
using Ordering.Application.DTO;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.GetUserOrders;

public sealed class GetUserOrdersHandler(
    IMapper mapper,
    IOrderRepository orderRepository) : IRequestHandler<GetUserOrdersQuery, IReadOnlyList<UserOrderDto>>
{
    public async Task<IReadOnlyList<UserOrderDto>> Handle(
        GetUserOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetUserOrdersByUserNameAsync(request.Username, cancellationToken);
        var mappedOrders = mapper.Map<IReadOnlyList<UserOrderDto>>(orders);
        return mappedOrders;
    }
}