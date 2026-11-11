using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Infrastructure.Persistence.Seed;

public static class ReminderSeeder
{
    public static async Task SeedAsync(PharmacyDbContext db)
    {
        var customer = await db.Users.FirstOrDefaultAsync(u => u.Email == UserSeeder.CustomerEmail);
        var enalapril = await db.Products.FirstOrDefaultAsync(p => p.Name.StartsWith("Еналаприл"));
        if (customer is null || enalapril is null) return;

        db.MedicationReminders.Add(MedicationReminder.Create(
            customer.Id, enalapril.Id, 30, DateTime.UtcNow.AddMinutes(1), "Приймати щоранку по 1 таблетці."));
        await db.SaveChangesAsync();
    }
}
