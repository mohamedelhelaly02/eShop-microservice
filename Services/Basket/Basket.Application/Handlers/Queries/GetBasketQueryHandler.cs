using AutoMapper;
using Basket.Application.Queries;
using Basket.Application.Responses;
using Basket.Core.Repository;
using MediatR;

namespace Basket.Application.Handlers.Queries;

public sealed class GetBasketQueryHandler(
    IMapper mapper,
    IBasketRepository basketRepository) : IRequestHandler<GetBasketQuery, BasketDto?>
{
    public async Task<BasketDto?> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        var basket = await basketRepository.GetBasketAsync(request.UserName, cancellationToken);

        return basket is null
            ? null
            : mapper.Map<BasketDto>(basket);
    }
}
