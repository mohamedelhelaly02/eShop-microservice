namespace Basket.Application.Responses;

public sealed class BasketDto
{
    public string UserName { get; set; } = string.Empty;
    public List<BasketItemDto> CartItems { get; set; } = [];
    public decimal TotalPrice { get; set; }
}
