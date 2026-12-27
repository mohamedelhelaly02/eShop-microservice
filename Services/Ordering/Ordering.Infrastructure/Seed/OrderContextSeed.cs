using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ordering.Core.Entities;
using Ordering.Infrastructure.Data;

namespace Ordering.Infrastructure.Seed;

public class OrderContextSeed
{
    public static async Task SeedAsync(
        OrderDbContext dbContext,
        ILogger<OrderContextSeed> logger)
    {
        if (!await dbContext.Orders.AnyAsync())
        {
            await dbContext.Orders.AddRangeAsync(GetOrders());
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Ordering Database seeded!");
        }
    }

    private static IEnumerable<Order> GetOrders()
    {
        return
        [
            new Order
            {
                FirstName = "Mohamed",
                LastName = "Ehab",
                AddressLine = "Menoufia",
                CardName = "Mohamed ehab elhelaly",
                CardNumber = "1234567890123456",
                Country = "Egypt",
                Email = "me5260287@gmail.com",
                Expiration = "1/15",
                TotalPrice = 1500,
                PaymentMethod = 1,
                UserName = "MohamedEhab",
                Cvv = "123",
                State = "EG",
                ZipCode = "7111",
            }
        ];
    }
}
