using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Common;
using Ordering.Core.Entities;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.Checkout;

public sealed class CheckoutCommandHandler(
    IMapper mapper,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CheckoutCommandHandler> logger) : IRequestHandler<CheckoutCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        var order = mapper.Map<Order>(request);
        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Order with id '{OrderId}' successfully generated.", order.Id);
        }

        return Result<int>.Success(order.Id);
    }
}
