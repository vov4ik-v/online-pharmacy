using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pharmacy.Application.Auth;
using Pharmacy.Domain.Users;
using Pharmacy.Infrastructure.Persistence.Seed;

namespace Pharmacy.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

        await db.Database.MigrateAsync();

        if (!await db.Products.AnyAsync())
        {
            await CatalogSeeder.SeedAsync(db);
            logger.LogInformation("Каталог заповнено тестовими даними.");
        }

        if (!await db.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            await UserSeeder.SeedAsync(db, hasher);
            logger.LogInformation("Створено тестових користувачів: адміністратора, фармацевтів і клієнта.");
        }

        if (!await db.Users.AnyAsync(u => u.Email == LoyaltySeeder.SocialEmail))
        {
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            await LoyaltySeeder.SeedAsync(db, hasher);
            logger.LogInformation("Видано картки лояльності й створено клієнтів соціальної та преміум-категорій.");
        }

        if (!await db.MedicationReminders.AnyAsync())
        {
            await ReminderSeeder.SeedAsync(db);
            logger.LogInformation("Додано тестове нагадування про препарат.");
        }

        if (!await db.Promotions.AnyAsync())
        {
            await PromotionSeeder.SeedAsync(db);
            logger.LogInformation("Додано тестові акції.");
        }
    }
}
