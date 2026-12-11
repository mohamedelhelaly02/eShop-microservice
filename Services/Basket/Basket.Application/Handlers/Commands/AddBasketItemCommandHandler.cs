using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Responses;
using Basket.Core.Entities;
using Basket.Core.Repository;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class AddBasketItemCommandHandler(
    IMapper mapper,
    IBasketRepository basketRepository) : IRequestHandler<AddBasketItemCommand, BasketDto>
{
    public async Task<BasketDto> Handle(AddBasketItemCommand request, CancellationToken cancellationToken)
    {
        var cartItem = mapper.Map<ShoppingCartItem>(request.BasketItem);

        var basket = await basketRepository.AddItemAsync(
            request.UserName,
            cartItem,
            cancellationToken);

        return mapper.Map<BasketDto>(basket);
    }
}
