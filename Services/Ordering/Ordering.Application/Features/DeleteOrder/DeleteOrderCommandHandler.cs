using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Common;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.DeleteOrder;

public sealed class DeleteOrderCommandHandler(
    ILogger<DeleteOrderCommandHandler> logger,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteOrderCommand, Result>
{
    public async Task<Result> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure(Error.NotFound("Order.NotFound", $"Order {request.OrderId} was not found."));
        }

        orderRepository.Delete(order);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Order with id {OrderId} is deleted.", request.OrderId);

        return Result.Success();
    }
}
