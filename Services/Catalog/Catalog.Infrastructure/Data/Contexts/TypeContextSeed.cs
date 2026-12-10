using System.Text.Json;
using Catalog.Core.Entities;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Data.Contexts;

public static class TypeContextSeed
{
    public static async Task SeedDataAsync(IMongoCollection<ProductType> typeCollection)
    {
        bool hasTypes = await typeCollection.Find(_ => true).AnyAsync();
        if (!hasTypes)
        {
            string filePath = Path.Combine("Data", "SeedData", "types.json");
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Seed file does not exist: {filePath}");
                return;
            }

            string jsonData = await File.ReadAllTextAsync(filePath);

            IEnumerable<ProductType>? types = JsonSerializer.Deserialize<IEnumerable<ProductType>>(jsonData);

            if (types?.Any() is true)
                await typeCollection.InsertManyAsync(types);
        }

        return;
    }
}
