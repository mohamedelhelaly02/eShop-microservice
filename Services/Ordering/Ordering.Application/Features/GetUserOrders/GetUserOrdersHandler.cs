using AutoMapper;
using MediatR;
using Ordering.Application.Common;
using Ordering.Application.Responses;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.GetUserOrders;

public sealed class GetUserOrdersHandler(
    IMapper mapper,
    IOrderRepository orderRepository) : IRequestHandler<GetUserOrdersQuery, Result<IReadOnlyList<UserOrderDto>>>
{
    public async Task<Result<IReadOnlyList<UserOrderDto>>> Handle(
        GetUserOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetUserOrdersByUserNameAsync(request.Username, cancellationToken);
        var mappedOrders = mapper.Map<IReadOnlyList<UserOrderDto>>(orders);
        return Result<IReadOnlyList<UserOrderDto>>.Success(mappedOrders);
    }
}