namespace Basket.Application.Responses;

public sealed record BasketItemDto(
    string ProductId,
    string ProductName,
    string Image,
    int Quantity,
    decimal Price
);

