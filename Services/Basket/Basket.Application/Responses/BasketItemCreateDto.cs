namespace Basket.Application.Responses;

public sealed record BasketItemCreateDto(
    string ProductId,
    string ProductName,
    string Image,
    int Quantity,
    decimal Price
);

