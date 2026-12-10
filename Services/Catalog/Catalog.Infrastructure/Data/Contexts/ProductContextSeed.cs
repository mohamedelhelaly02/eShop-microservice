using System.Text.Json;
using Catalog.Core.Entities;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Data.Contexts;

public static class ProductContextSeed
{
    public static async Task SeedDataAsync(IMongoCollection<Product> productCollection)
    {
        bool hasProducts = await productCollection.Find(_ => true).AnyAsync();
        if (!hasProducts)
        {
            string filePath = Path.Combine("Data", "SeedData", "products.json");
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Seed file does not exist: {filePath}");
                return;
            }

            string jsonData = await File.ReadAllTextAsync(filePath);

            IEnumerable<Product>? products = JsonSerializer.Deserialize<IEnumerable<Product>>(jsonData);

            if (products?.Any() is true)
                await productCollection.InsertManyAsync(products);
        }

        return;
    }
}
