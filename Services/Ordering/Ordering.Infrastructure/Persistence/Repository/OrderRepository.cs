using Microsoft.EntityFrameworkCore;
using Ordering.Core.Entities;
using Ordering.Core.Repository;
using Ordering.Infrastructure.Persistence.Data;

namespace Ordering.Infrastructure.Persistence.Repository;

public sealed class OrderRepository(OrderDbContext dbContext) : AsyncRepository<Order>(dbContext), IOrderRepository
{
    public Task<IReadOnlyList<Order>> GetUserOrdersByUserNameAsync(string username, CancellationToken cancellationToken = default)
        => GetAllAsync(order => order.UserName == username, cancellationToken);
}
