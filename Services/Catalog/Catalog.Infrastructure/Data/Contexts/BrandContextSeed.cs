using System.Text.Json;
using Catalog.Core.Entities;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Data.Contexts;

public static class BrandContextSeed
{
    public static async Task SeedDataAsync(IMongoCollection<ProductBrand> brandCollection)
    {
        bool hasBrands = await brandCollection.Find(_ => true).AnyAsync();
        if (!hasBrands)
        {
            string filePath = Path.Combine("Data", "SeedData", "brands.json");
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Seed file does not exist: {filePath}");
                return;
            }

            string jsonData = await File.ReadAllTextAsync(filePath);

            IEnumerable<ProductBrand>? brands = JsonSerializer.Deserialize<IEnumerable<ProductBrand>>(jsonData);

            if (brands?.Any() is true)
                await brandCollection.InsertManyAsync(brands);
        }

        return;
    }
}
