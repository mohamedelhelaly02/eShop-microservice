using Discount.Core.Entities;

namespace Discount.Core.Repository;

public interface IDiscountRepository
{
    Task<Coupon> CreateDiscountAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task<Coupon?> GetDiscountAsync(string productId, CancellationToken cancellationToken = default);
    Task<bool> UpdateDiscountAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task<bool> DeleteDiscountAsync(string productId, CancellationToken cancellationToken = default);
}
