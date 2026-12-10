using Catalog.Core.Entities;

namespace Catalog.Core.Repository;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken);
    Task<Product> GetProductAsync(string id, CancellationToken cancellationToken);
    Task<Product> CreateProductAsync(Product product);
    Task<IEnumerable<Product>> GetProductsByNameAsync(string name, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> GetProductsByBrandAsync(string name, CancellationToken cancellationToken);
    Task<bool> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(Product product);
}