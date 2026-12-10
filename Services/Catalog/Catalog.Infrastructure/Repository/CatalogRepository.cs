using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Catalog.Core.Entities;
using Catalog.Core.Repository;
using Catalog.Core.Specs;
using Catalog.Infrastructure.Data.Contexts;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Repository;

public sealed class CatalogRepository(ICatalogContext context) : IProductRepository, IBrandRepository, ITypeRepository
{
    public async Task<IEnumerable<ProductBrand>> GetAllBrandsAsync(CancellationToken cancellationToken)
        => await context.Brands.Find(_ => true).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetAllProductsAsync(CatalogQueryFilter catalogQueryFilter, CancellationToken cancellationToken)
    {
        var filter = BuildFilter(catalogQueryFilter);

        var query = context.Products.Find(filter);

        if (!(string.IsNullOrWhiteSpace(catalogQueryFilter.SortBy) && string.IsNullOrEmpty(catalogQueryFilter.SortBy)))
        {
            var sortBy = catalogQueryFilter.SortBy?.Trim().Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();

            query = sortBy switch
            {
                "priceasc" or "asc" => query.Sort(Builders<Product>.Sort.Ascending(p => p.Price)),
                "pricedesc" or "desc" => query.Sort(Builders<Product>.Sort.Descending(p => p.Price)),
                "nameasc" or "name" => query.Sort(Builders<Product>.Sort.Ascending(p => p.Name)),
                "namedesc" => query.Sort(Builders<Product>.Sort.Descending(p => p.Name)),
                _ => query.Sort(Builders<Product>.Sort.Ascending(p => p.Name))
            };
        }

        return await query
            .Skip((catalogQueryFilter.PageNumber - 1) * catalogQueryFilter.PageSize)
            .Limit(catalogQueryFilter.PageSize)
            .ToListAsync(cancellationToken);
    }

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

    public async Task<bool> DeleteProductAsync(string id)
    {
        var deleteResult = await context.Products.DeleteOneAsync(p => p.Id == id);
        return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
    }

    public async Task<long> GetTotalRecordsAsync(CatalogQueryFilter catalogQueryFilter)
    {
        var filter = BuildFilter(catalogQueryFilter);
        var query = context.Products.Find(filter);
        return await query.CountDocumentsAsync();
    }

    private static FilterDefinition<Product> BuildFilter(CatalogQueryFilter catalogQueryFilter)
    {
        var filter = Builders<Product>.Filter.Empty;

        if (!(string.IsNullOrWhiteSpace(catalogQueryFilter.Search) && string.IsNullOrEmpty(catalogQueryFilter.Search)))
        {
            var pattern = Regex.Escape(catalogQueryFilter.Search);

            var searchFilter = Builders<Product>.Filter.Or(
                Builders<Product>.Filter.Regex(p => p.Name, new BsonRegularExpression(pattern, "i")),
                Builders<Product>.Filter.Regex(p => p.Description, new BsonRegularExpression(pattern, "i"))
            );

            filter &= searchFilter;
        }

        if (!string.IsNullOrEmpty(catalogQueryFilter.BrandId))
        {
            var brandFilter = Builders<Product>.Filter.Eq(p => p.Brand.Id, catalogQueryFilter.BrandId);

            filter &= brandFilter;
        }

        if (!string.IsNullOrEmpty(catalogQueryFilter.TypeId))
        {
            var typeFilter = Builders<Product>.Filter.Eq(p => p.Type.Id, catalogQueryFilter.TypeId);

            filter &= typeFilter;
        }

        return filter;
    }
}
