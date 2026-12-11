namespace Basket.Application.Responses;

public sealed record BasketDto(
    string UserName,
    List<BasketItemDto> CartItems
);
