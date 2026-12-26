using Ordering.Core.Entities;

namespace Ordering.Core.Repository;

public interface IOrderRepository : IAsyncRepository<Order>
{
    Task<IReadOnlyList<Order>> GetUserOrdersByUserNameAsync(string username, CancellationToken cancellationToken = default);
}
