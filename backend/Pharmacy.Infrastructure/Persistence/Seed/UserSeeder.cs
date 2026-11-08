using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Auth;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Seed;

public static class UserSeeder
{
    public const string AdminEmail = "admin@pharmacy.ua";
    public const string AdminPassword = "Admin12345";
    public const string PharmacistPassword = "Pharm12345";
    public const string CustomerEmail = "customer@pharmacy.ua";
    public const string CustomerPassword = "Customer123";

    private static readonly string[] PharmacistNames =
    [
        "Олена Коваль", "Андрій Мельник", "Ірина Шевчук", "Тарас Бойко",
        "Марія Ткачук", "Олег Кравець", "Наталія Романюк", "Юрій Савчук"
    ];

    public static async Task SeedAsync(PharmacyDbContext db, IPasswordHasher hasher)
    {
        var pharmacyIds = await db.Pharmacies.OrderBy(p => p.Id).Select(p => p.Id).ToListAsync();

        var users = new List<User>
        {
            User.CreateAdmin(AdminEmail, hasher.Hash(AdminPassword), "Адміністратор мережі"),
            User.CreateCustomer(CustomerEmail, hasher.Hash(CustomerPassword), "Петро Демченко", "+380501234567")
        };

        var pharmacistHash = hasher.Hash(PharmacistPassword);
        for (var i = 0; i < pharmacyIds.Count; i++)
        {
            users.Add(User.CreatePharmacist(
                $"pharmacist{i + 1}@pharmacy.ua",
                pharmacistHash,
                PharmacistNames[i % PharmacistNames.Length],
                null,
                pharmacyIds[i]));
        }

        db.Users.AddRange(users);
        await db.SaveChangesAsync();
    }
}
