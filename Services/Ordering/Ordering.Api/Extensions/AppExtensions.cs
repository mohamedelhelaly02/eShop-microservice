using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polly;

namespace Ordering.Api.Extensions;

public static class AppExtensions
{
    public static IApplicationBuilder MigrateDatabase<TContext>(
        this IApplicationBuilder app, Action<TContext, IServiceProvider> seeder) where TContext : DbContext
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<TContext>>();
        var context = services.GetService<TContext>();

        try
        {
            logger.LogInformation($"Started db migration: {typeof(TContext).Name}");

            var retry = Policy.Handle<SqlException>()
                .WaitAndRetry(
                    retryCount: 5,
                    sleepDurationProvider: retryAttempts =>
                        TimeSpan.FromSeconds(Math.Pow(2, retryAttempts)),
                    onRetry: (exception, span, context) =>
                    {
                        logger.LogInformation($"Retrying because of {exception} {span}");
                    }
                );

            retry.Execute(() => CallSeeder(seeder, context, services));
            logger.LogInformation($"Finished db migrations {typeof(TContext).Name}");

        }
        catch (Exception)
        {
            logger.LogInformation($"An error occured while db migrations {typeof(TContext).Name}");
        }

        return app;
    }

    private static void CallSeeder<TContext>(
        Action<TContext, IServiceProvider> seeder,
        TContext context, IServiceProvider services) where TContext : DbContext
    {
        context.Database.Migrate();
        seeder(context, services);
    }
}
