using Discount.Core.Repository;
using Discount.Infrastructure.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Microsoft.Extensions.Logging;
using Dapper;

namespace Discount.Infrastructure;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddDiscountInfrastructure(IConfiguration configuration)
        {
            services.AddSingleton(_ =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
                }

                return NpgsqlDataSource.Create(connectionString);
            });

            services.AddScoped<IDiscountRepository, DiscountRepository>();

            return services;
        }
    }


    extension(IApplicationBuilder app)
    {
        public IApplicationBuilder ApplyMigrations<TContext>()
        {
            using var scope = app.ApplicationServices.CreateScope();

            var configuration = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            var logger = scope.ServiceProvider
                .GetRequiredService<ILogger<TContext>>();

            try
            {
                logger.LogInformation(
                    "Started applying Discount database migrations...");

                using var connection = new NpgsqlConnection(
                    configuration.GetConnectionString("DefaultConnection"));

                connection.Open();

                const string createTableSql = """
                CREATE TABLE IF NOT EXISTS coupons
                (
                    Id UUID PRIMARY KEY,
                    Code VARCHAR(100) NOT NULL UNIQUE,
                    ProductId VARCHAR(100) NOT NULL,
                    ProductName VARCHAR(200) NOT NULL,
                    Description VARCHAR(500),
                    Amount DECIMAL(18,2) NOT NULL,
                    DiscountType INT NOT NULL,

                    CONSTRAINT ck_coupons_amount
                        CHECK (Amount > 0),

                    CONSTRAINT ck_coupons_discount_type
                        CHECK (DiscountType IN (0, 1)),

                    CONSTRAINT ck_coupons_percent
                        CHECK (DiscountType <> 1 OR Amount <= 100)
                );
                """;

                connection.Execute(createTableSql);

                logger.LogInformation(
                    "Coupons table created successfully.");

                const string seedSql = """
                    INSERT INTO coupons
                    (Id, Code, ProductId, ProductName, Description, Amount, DiscountType)
                    SELECT *
                    FROM (
                        VALUES
                        (
                            '11111111-1111-1111-1111-111111111111'::UUID,
                            'IPHONE10',
                            '650000000000000000000201',
                            'Apple iPhone 15 Pro',
                            '10% discount on Apple iPhone 15',
                            10::DECIMAL,
                            1
                        ),
                        (
                            '22222222-2222-2222-2222-222222222222'::UUID,
                            'SAMSUNG500',
                            '650000000000000000000204',
                            'Samsung Galaxy S24 Ultra',
                            'Fixed discount of 500',
                            500::DECIMAL,
                            0
                        )
                    ) AS seed(Id, Code, ProductId, ProductName, Description, Amount, DiscountType)
                    WHERE NOT EXISTS (
                        SELECT 1 FROM coupons
                    );
                    """;

                var affectedRows = connection.Execute(seedSql);

                if (affectedRows > 0)
                    logger.LogInformation("Coupons seed data inserted successfully.");
                else
                    logger.LogInformation("Coupons table already contains data. Seeding skipped.");

                logger.LogInformation("Discount database migrations applied successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while applying Discount database migrations.");

                throw;
            }

            return app;
        }
    }

}
