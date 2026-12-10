using Catalog.Core.Entities;
using Catalog.Core.Repository;
using Catalog.Infrastructure.Data.Contexts;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Repository;

public sealed class CatalogRepository(ICatalogContext context) : IProductRepository, IBrandRepository, ITypeRepository
{
    public async Task<IEnumerable<ProductBrand>> GetAllBrandsAsync(CancellationToken cancellationToken)
        => await context.Brands.Find(_ => true).ToListAsync(cancellationToken);

    public async Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken)
        => await context.Products.Find(_ => true).ToListAsync(cancellationToken);

    public async Task<IEnumerable<ProductType>> GetAllTypesAsync(CancellationToken cancellationToken)
        => await context.Types.Find(_ => true).ToListAsync(cancellationToken);

    public Task<Product> GetProductAsync(string id, CancellationToken cancellationToken)
        => context.Products.Find(p => p.Id == id).FirstOrDefaultAsync(cancellationToken);

    public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string name, CancellationToken cancellationToken)
        => await context.Products.Find(p => p.Brand.Name == name).ToListAsync(cancellationToken);

    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name, CancellationToken cancellationToken)
        => await context.Products.Find(p => p.Name == name).ToListAsync(cancellationToken);

    public async Task<bool> UpdateProductAsync(Product product)
    {
        var updateResult = await context.Products.ReplaceOneAsync(p => p.Id == product.Id, product);
        return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        await context.Products.InsertOneAsync(product);
        return product;
    }

    public async Task<bool> DeleteProductAsync(Product product)
    {
        var deleteResult = await context.Products.DeleteOneAsync(p => p.Id == product.Id);
        return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
    }
}
