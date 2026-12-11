using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Responses;
using Basket.Core.Repository;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class UpdateBasketItemQuantityCommandHandler(
    IMapper mapper,
    IBasketRepository basketRepository) : IRequestHandler<UpdateBasketItemQuantityCommand, BasketDto?>
{
    public async Task<BasketDto?> Handle(UpdateBasketItemQuantityCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketRepository.UpdateBasketItemQuantityAsync(
            request.UserName,
            request.ProductId,
            request.Quantity,
            cancellationToken);

        return basket is null
            ? null
            : mapper.Map<BasketDto>(basket);
    }
}
