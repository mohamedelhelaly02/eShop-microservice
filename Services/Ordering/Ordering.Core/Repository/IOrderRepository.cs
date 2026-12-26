using Ordering.Core.Entities;

namespace Ordering.Core.Repository;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetUserOrdersAsync(string email, CancellationToken cancellationToken = default);
}
