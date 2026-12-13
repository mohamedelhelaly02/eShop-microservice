using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.GrpcServices;
using Basket.Application.Responses;
using Basket.Core.Entities;
using Basket.Core.Repository;
using Discount.Grpc.Protos;
using MediatR;

namespace Basket.Application.Handlers.Commands;

public sealed class UpdateBasketCommandHandler(
    IMapper mapper,
    IBasketRepository basketRepository,
    DiscountService discountService) : IRequestHandler<UpdateBasketCommand, BasketDto>
{
    public async Task<BasketDto> Handle(UpdateBasketCommand request, CancellationToken cancellationToken)
    {
        foreach (var item in request.Items)
        {
            var coupon = await discountService.GetProductDiscountAsync(item.ProductId, cancellationToken);
            switch (coupon)
            {
                case { DiscountType: DiscountType.Fixed }:
                    item.Price -= (decimal)coupon.Amount;
                    break;

                case { DiscountType: DiscountType.Percentage }:
                    item.Price -= item.Price * (decimal)coupon.Amount / 100;
                    break;
            }

        }

        var mappedCartItems = mapper.Map<List<ShoppingCartItem>>(request.Items);

        var shoppingCart = new ShoppingCart { UserName = request.UserName, CartItems = mappedCartItems };

        var updatedBasket = await basketRepository.UpdateBasketAsync(shoppingCart, cancellationToken);

        return mapper.Map<BasketDto>(updatedBasket);
    }
}
