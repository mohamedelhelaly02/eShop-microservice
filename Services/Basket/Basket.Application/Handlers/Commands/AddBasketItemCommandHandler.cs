using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.GrpcServices;
using Basket.Application.Responses;
using Basket.Core.Entities;
using Basket.Core.Repository;
using Discount.Grpc.Protos;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class AddBasketItemCommandHandler(
    IMapper mapper,
    IBasketRepository basketRepository,
    DiscountService discountService) : IRequestHandler<AddBasketItemCommand, BasketDto>
{
    public async Task<BasketDto> Handle(AddBasketItemCommand request, CancellationToken cancellationToken)
    {
        var cartItem = mapper.Map<ShoppingCartItem>(request.BasketItem);

        var coupon = await discountService.GetProductDiscountAsync(cartItem.ProductId, cancellationToken);

        if (coupon is not null && coupon.Amount > 0)
        {
            switch (coupon)
            {
                case { DiscountType: DiscountType.Fixed }:
                    cartItem.Price -= (decimal)coupon.Amount;
                    break;
                case { DiscountType: DiscountType.Percentage }:
                    cartItem.Price -= cartItem.Price * (decimal)coupon.Amount / 100;
                    break;
            }
        }

        var basket = await basketRepository.AddItemAsync(
            request.UserName,
            cartItem,
            cancellationToken);

        return mapper.Map<BasketDto>(basket);
    }
}
