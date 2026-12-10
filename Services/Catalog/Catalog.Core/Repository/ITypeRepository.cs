using Catalog.Core.Entities;

namespace Catalog.Core.Repository;

public interface ITypeRepository
{
    Task<IEnumerable<ProductType>> GetAllTypesAsync(CancellationToken cancellationToken);
}
