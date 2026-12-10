using Catalog.Core.Entities;
using Catalog.Core.Specs;

namespace Catalog.Core.Repository;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CatalogQueryFilter catalogQueryFilter, CancellationToken cancellationToken);
    Task<Product> GetProductAsync(string id, CancellationToken cancellationToken);
    Task<Product> CreateProductAsync(Product product);
    Task<IEnumerable<Product>> GetProductsByNameAsync(string name, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> GetProductsByBrandAsync(string name, CancellationToken cancellationToken);
    Task<bool> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(string id);
    Task<long> GetTotalRecordsAsync(CatalogQueryFilter catalogQueryFilter);
}