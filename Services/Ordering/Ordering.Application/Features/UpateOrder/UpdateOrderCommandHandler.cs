using AutoMapper;
using MediatR;
using Ordering.Application.Common;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.UpateOrder;

public sealed class UpdateOrderCommandHandler(
    IMapper mapper,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateOrderCommand, Result>
{
    public async Task<Result> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
        {
            return Result.Failure(Error.NotFound("Order.NotFound", $"Order {request.Id} was not found."));
        }

        mapper.Map(request, order);
        orderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
