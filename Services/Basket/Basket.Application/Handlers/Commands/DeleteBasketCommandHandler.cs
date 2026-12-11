using Basket.Application.Commands;
using Basket.Core.Repository;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class DeleteBasketCommandHandler(
    IBasketRepository basketRepository) : IRequestHandler<DeleteBasketCommand, bool>
{
    public Task<bool> Handle(DeleteBasketCommand request, CancellationToken cancellationToken)
        => basketRepository.DeleteBasketAsync(request.UserName, cancellationToken);
}
