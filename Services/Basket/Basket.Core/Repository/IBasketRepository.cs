using Basket.Core.Entities;

namespace Basket.Core.Repository;

public interface IBasketRepository
{
    Task<ShoppingCart?> GetBasketAsync(
        string userName,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart> AddItemAsync(
        string userName,
        ShoppingCartItem item,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart> UpdateBasketAsync(
        ShoppingCart basket,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart?> RemoveBasketItemAsync(
        string userName,
        string productId,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart?> UpdateBasketItemQuantityAsync(
        string userName,
        string productId,
        int quantity,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart?> DeleteBasketAsync(
        string userName,
        CancellationToken cancellationToken = default);
}
