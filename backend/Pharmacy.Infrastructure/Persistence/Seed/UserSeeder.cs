using Pharmacy.Application.Auth;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Seed;

public static class UserSeeder
{
    public const string AdminEmail = "admin@pharmacy.ua";
    public const string AdminPassword = "Admin12345";
    public const string CustomerEmail = "customer@pharmacy.ua";
    public const string CustomerPassword = "Customer123";

    public static async Task SeedAsync(PharmacyDbContext db, IPasswordHasher hasher)
    {
        var users = new List<User>
        {
            User.CreateAdmin(AdminEmail, hasher.Hash(AdminPassword), "Адміністратор мережі"),
            User.CreateCustomer(CustomerEmail, hasher.Hash(CustomerPassword), "Петро Демченко", "+380501234567")
        };

        db.Users.AddRange(users);
        await db.SaveChangesAsync();
    }
}
