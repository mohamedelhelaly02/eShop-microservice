using Ordering.Core.Repository;

namespace Ordering.Infrastructure.Persistence;

public sealed class UnitOfWork(OrderDbContext dbContext) : IUnitOfWork, IAsyncDisposable
{
    public ValueTask DisposeAsync() => dbContext.DisposeAsync();

    public Task<int> SaveChangesAsync(CancellationToken cancellation = default) => dbContext.SaveChangesAsync(cancellation);
}
