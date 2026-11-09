using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Promotions;

namespace Pharmacy.Infrastructure.Persistence.Seed;

public static class PromotionSeeder
{
    public static async Task SeedAsync(PharmacyDbContext db)
    {
        var now = DateTime.UtcNow;
        var vitamins = await db.Categories.FirstAsync(c => c.Slug == "vitamins");
        var nurofen = await db.Products.FirstAsync(p => p.Name.StartsWith("Нурофен"));

        db.Promotions.AddRange(
            Promotion.Create(
                "Тиждень вітамінів",
                "Знижка 15% на всі вітаміни та добавки",
                15m, null, vitamins.Id, now.AddDays(-1), now.AddDays(30)),
            Promotion.Create(
                "Нурофен дешевше",
                "Знижка 10% на Нурофен 200 мг",
                10m, nurofen.Id, null, now.AddDays(-1), now.AddDays(14)));

        await db.SaveChangesAsync();
    }
}
