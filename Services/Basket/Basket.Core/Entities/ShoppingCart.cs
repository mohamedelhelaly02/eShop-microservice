namespace Basket.Core.Entities;

public class ShoppingCart
{
    public string UserName { get; }

    private readonly List<ShoppingCartItem> _cartItems = [];
    public IReadOnlyCollection<ShoppingCartItem> CartItems => _cartItems.AsReadOnly();

    public ShoppingCart(string userName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);

        UserName = userName;
    }

    public ShoppingCart AddItem(ShoppingCartItem cartItem)
    {
        var existingItem = CartItems.FirstOrDefault(x => x.ProductId == cartItem.ProductId);

        if (existingItem is not null)
            existingItem.SetQuantity(existingItem.Quantity + cartItem.Quantity);
        else
            _cartItems.Add(cartItem);

        return this;
    }

    public ShoppingCart RemoveItem(string productId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);

        _cartItems.RemoveAll(
            x => x.ProductId == productId);

        return this;
    }

    public ShoppingCart UpdateItemQuantity(string productId, int quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));

        var item = _cartItems.FirstOrDefault(
            x => x.ProductId == productId) ?? throw new InvalidOperationException("Product does not exist in the cart.");

        item.SetQuantity(quantity);

        return this;
    }

    public void ClearCart() => _cartItems.Clear();
}