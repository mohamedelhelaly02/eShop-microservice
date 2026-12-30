using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Common;
using Ordering.Core.Entities;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.CheckoutV2;

public class CheckoutV2Handler(
     IMapper mapper,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CheckoutV2Handler> logger) : IRequestHandler<CheckoutV2Command, Result<int>>
{
    public async Task<Result<int>> Handle(CheckoutV2Command request, CancellationToken cancellationToken)
    {
        var order = mapper.Map<Order>(request);
        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Order with id '{OrderId}' successfully generated v2.", order.Id);
        return Result<int>.Success(order.Id);
    }
}
