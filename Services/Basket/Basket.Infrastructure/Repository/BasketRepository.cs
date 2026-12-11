using System.Text.Json;
using Basket.Core.Entities;
using Basket.Core.Repository;
using StackExchange.Redis;

namespace Basket.Infrastructure.Repository;

public sealed class BasketRepository : IBasketRepository
{
    private readonly IDatabase _database;

    private static readonly TimeSpan BasketExpiration =
       TimeSpan.FromDays(30);

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static string GetBasketKey(string userName) => $"basket:{userName}";

    public BasketRepository(IConnectionMultiplexer multiplexer)
    {
        _database = multiplexer.GetDatabase();
    }

    public async Task<ShoppingCart> AddItemAsync(string userName, ShoppingCartItem item, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(item.Quantity, nameof(item.Quantity));

        var basket = await GetBasketAsync(userName, cancellationToken) ?? new ShoppingCart
        {
            UserName = userName
        };

        var existingItem = basket.CartItems.FirstOrDefault(x => x.ProductId == item.ProductId);

        if (existingItem is not null)
            existingItem.Quantity += item.Quantity;
        else
            basket.CartItems.Add(item);

        return await UpdateBasketAsync(basket, cancellationToken);
    }

    public async Task<bool> DeleteBasketAsync(string userName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        return await _database.KeyDeleteAsync(GetBasketKey(userName));
    }

    public async Task<ShoppingCart?> GetBasketAsync(string userName, CancellationToken cancellationToken = default)
    {
        var data = await _database.StringGetAsync(GetBasketKey(userName));

        if (data.IsNullOrEmpty) return null;

        var basket = JsonSerializer.Deserialize<ShoppingCart>(data.ToString(), _jsonOptions);

        return basket;
    }

    public async Task<ShoppingCart?> RemoveBasketItemAsync(string userName, string productId, CancellationToken cancellationToken = default)
    {
        var basket = await GetBasketAsync(userName, cancellationToken);

        if (basket is null) return null;

        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        basket.CartItems.RemoveAll(x => x.ProductId == productId);

        return await UpdateBasketAsync(basket, cancellationToken);
    }

    public async Task<ShoppingCart> UpdateBasketAsync(ShoppingCart basket, CancellationToken cancellationToken = default)
    {
        var data = JsonSerializer.Serialize(basket);

        await _database.StringSetAsync(
            GetBasketKey(basket.UserName),
            data,
            BasketExpiration);

        return basket;
    }

    public async Task<ShoppingCart?> UpdateBasketItemQuantityAsync(string userName, string productId, int quantity, CancellationToken cancellationToken = default)
    {
        var basket = await GetBasketAsync(userName, cancellationToken);

        if (basket is null)
            return null;

        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));

        var item = basket.CartItems.FirstOrDefault(x => x.ProductId == productId)
            ?? throw new InvalidOperationException("Product does not exist in the cart.");

        item.Quantity = quantity;

        return await UpdateBasketAsync(basket, cancellationToken);
    }
}
