namespace Basket.Core.Entities;

public class ShoppingCartItem(
    string productId,
    string productName,
    string image,
    int quantity,
    decimal price)
{
    public string ProductId { get; } = productId;

    public string ProductName { get; } = productName;

    public string Image { get; } = image;
    public int Quantity { get; private set; } = quantity;
    public decimal Price { get; } = price;

    public decimal TotalPrice => Quantity * Price;

    public void SetQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        Quantity = quantity;
    }
}