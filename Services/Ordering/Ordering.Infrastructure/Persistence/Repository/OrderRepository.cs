using Microsoft.EntityFrameworkCore;
using Ordering.Core.Entities;
using Ordering.Core.Repository;

namespace Ordering.Infrastructure.Persistence.Repository;

public sealed class OrderRepository(OrderDbContext dbContext) : AsyncRepository<Order>(dbContext), IOrderRepository
{
    public async Task<IReadOnlyList<Order>> GetUserOrdersAsync(string email, CancellationToken cancellationToken = default)
        => await _set.AsNoTracking().Where(o => o.Email == email).ToListAsync(cancellationToken);
}
