using Ordering.Core.Repository;
using Ordering.Infrastructure.Data;

namespace Ordering.Infrastructure.Repository;

public sealed class UnitOfWork(OrderDbContext dbContext) : IUnitOfWork, IAsyncDisposable
{
    public ValueTask DisposeAsync() => dbContext.DisposeAsync();

    public Task<int> SaveChangesAsync(CancellationToken cancellation = default) => dbContext.SaveChangesAsync(cancellation);
}
