using AutoMapper;
using MediatR;
using Ordering.Application.Common;
using Ordering.Application.Responses;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.GetOrder;

public sealed class GetOrderQueryHandler(
    IMapper mapper, IOrderRepository orderRepository) : IRequestHandler<GetOrderQuery, Result<UserOrderDto>>
{
    public async Task<Result<UserOrderDto>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
        {
            return Result<UserOrderDto>.Failure(
                Error.NotFound("Order.NotFound", $"Order {request.Id} was not found."));
        }

        return Result<UserOrderDto>.Success(mapper.Map<UserOrderDto>(order));
    }
}
