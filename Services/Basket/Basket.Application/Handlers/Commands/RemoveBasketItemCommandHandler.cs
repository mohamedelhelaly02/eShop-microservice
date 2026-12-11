using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Responses;
using Basket.Core.Repository;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class RemoveBasketItemCommandHandler(
    IMapper mapper,
    IBasketRepository basketRepository) : IRequestHandler<RemoveBasketItemCommand, BasketDto?>
{
    public async Task<BasketDto?> Handle(RemoveBasketItemCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketRepository.RemoveBasketItemAsync(
            request.UserName,
            request.ProductId,
            cancellationToken);

        return basket is null
            ? null
            : mapper.Map<BasketDto>(basket);
    }
}
