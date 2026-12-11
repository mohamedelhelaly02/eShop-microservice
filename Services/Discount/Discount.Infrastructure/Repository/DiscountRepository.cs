using Dapper;
using Discount.Core.Entities;
using Discount.Core.Repository;
using Npgsql;

namespace Discount.Infrastructure.Repository;

public sealed class DiscountRepository(NpgsqlDataSource dataSource) : IDiscountRepository
{
    public async Task<Coupon> CreateDiscountAsync(
        Coupon coupon,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(coupon);
        ArgumentException.ThrowIfNullOrWhiteSpace(coupon.ProductId);

        var id = coupon.Id == Guid.Empty ? Guid.NewGuid() : coupon.Id;
        const string sql = """
            INSERT INTO Coupons (Id, Code, ProductId, ProductName, Description, Amount, DiscountType)
            VALUES (@Id, @Code, @ProductId, @ProductName, @Description, @Amount, @DiscountType)
            RETURNING Id, Code, ProductId, ProductName, Description, Amount, DiscountType
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleAsync<Coupon>(
            new CommandDefinition(sql, new
            {
                Id = id,
                coupon.Code,
                coupon.ProductId,
                coupon.ProductName,
                coupon.Description,
                coupon.Amount,
                coupon.DiscountType
            }, cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteDiscountAsync(
        string productId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);

        const string sql = "DELETE FROM Coupons WHERE ProductId = @ProductId";
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(sql, new { ProductId = productId }, cancellationToken: cancellationToken));

        return affectedRows > 0;
    }

    public async Task<Coupon?> GetDiscountAsync(
        string productId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);

        const string sql = """
            SELECT Id, Code, ProductId, ProductName, Description, Amount, DiscountType
            FROM Coupons
            WHERE ProductId = @ProductId
            """;
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Coupon>(
            new CommandDefinition(sql, new { ProductId = productId }, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateDiscountAsync(
        Coupon coupon,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(coupon);

        const string sql = """
            UPDATE Coupons
            SET Code = @Code,
                ProductId = @ProductId,
                ProductName = @ProductName,
                Description = @Description,
                Amount = @Amount,
                DiscountType = @DiscountType
            WHERE Id = @Id
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(sql, coupon, cancellationToken: cancellationToken));

        return affectedRows > 0;
    }
}
