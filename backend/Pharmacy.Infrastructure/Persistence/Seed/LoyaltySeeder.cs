using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Auth;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Seed;

public static class LoyaltySeeder
{
    public const string SocialEmail = "social@pharmacy.ua";
    public const string PremiumEmail = "premium@pharmacy.ua";

    public static async Task SeedAsync(PharmacyDbContext db, IPasswordHasher hasher)
    {
        var customersWithoutCard = await db.Users
            .Where(u => u.Role == UserRole.Customer && u.LoyaltyCard == null)
            .ToListAsync();
        foreach (var customer in customersWithoutCard) customer.IssueLoyaltyCard();

        var passwordHash = hasher.Hash(UserSeeder.CustomerPassword);

        var social = User.CreateCustomer(SocialEmail, passwordHash, "Галина Литвин", "+380671112233");
        social.LoyaltyCard!.ChangeCategory(CustomerCategory.Social);
        social.LoyaltyCard.Accrue(30m, "Вітальні бонуси");

        var premium = User.CreateCustomer(PremiumEmail, passwordHash, "Остап Гнатюк", "+380931234567");
        premium.LoyaltyCard!.ChangeCategory(CustomerCategory.Premium);
        premium.LoyaltyCard.Accrue(100m, "Вітальні бонуси");
        premium.LoyaltyCard.Accrue(245.70m, "Бонуси за замовлення");
        premium.LoyaltyCard.Redeem(150m, "Оплата бонусами");

        db.Users.AddRange(social, premium);

        var demoCustomer = await db.Users
            .Include(u => u.LoyaltyCard)
            .FirstOrDefaultAsync(u => u.Email == UserSeeder.CustomerEmail);
        if (demoCustomer?.LoyaltyCard is { } card && card.BonusBalance == 0)
        {
            card.Accrue(30m, "Вітальні бонуси");
            card.Accrue(42.60m, "Бонуси за замовлення");
            card.Redeem(20m, "Оплата бонусами");
        }

        await db.SaveChangesAsync();
    }
}
