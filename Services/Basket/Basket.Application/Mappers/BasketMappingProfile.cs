using AutoMapper;
using Basket.Application.Responses;
using Basket.Core.Entities;

namespace Basket.Application.Mappers;

public class BasketMappingProfile : Profile
{
    public BasketMappingProfile()
    {
        CreateMap<ShoppingCartItem, BasketItemDto>();

        CreateMap<BasketItemDto, ShoppingCartItem>()
            .ConstructUsing(src => new ShoppingCartItem(
                src.ProductId,
                src.ProductName,
                src.Image,
                src.Quantity,
                src.Price
            ));

        CreateMap<BasketItemCreateDto, ShoppingCartItem>()
            .ConstructUsing(src => new ShoppingCartItem(
                src.ProductId,
                src.ProductName,
                src.Image,
                src.Quantity,
                src.Price
            ));

        CreateMap<ShoppingCart, BasketDto>();
    }
}
