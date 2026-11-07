using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pharmacy.Infrastructure.Persistence.Seed;

namespace Pharmacy.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>Застосовує міграції та заповнює порожню БД тестовими даними.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

        await db.Database.MigrateAsync();

        if (await db.Products.AnyAsync())
        {
            logger.LogInformation("БД вже містить дані, seed пропущено.");
            return;
        }

        await CatalogSeeder.SeedAsync(db);
        logger.LogInformation("БД заповнено тестовими даними.");
    }
}
