using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Responses;
using Basket.Core.Entities;
using Basket.Core.Repository;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class UpdateBasketCommandHandler(
    IMapper mapper,
    IBasketRepository basketRepository) : IRequestHandler<UpdateBasketCommand, BasketDto>
{
    public async Task<BasketDto> Handle(UpdateBasketCommand request, CancellationToken cancellationToken)
    {
        var basket = mapper.Map<ShoppingCart>(request.Basket);
        var updatedBasket = await basketRepository.UpdateBasketAsync(basket, cancellationToken);

        return mapper.Map<BasketDto>(updatedBasket);
    }
}
