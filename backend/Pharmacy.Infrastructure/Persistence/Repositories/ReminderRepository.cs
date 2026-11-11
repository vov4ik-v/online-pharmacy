using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Reminders;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class ReminderRepository(PharmacyDbContext db) : IReminderRepository
{
    public async Task AddAsync(MedicationReminder reminder, CancellationToken ct = default) =>
        await db.MedicationReminders.AddAsync(reminder, ct);

    public Task<MedicationReminder?> GetAsync(int userId, int id, CancellationToken ct = default) =>
        db.MedicationReminders.FirstOrDefaultAsync(r => r.UserId == userId && r.Id == id, ct);

    public Task<bool> ExistsAsync(int userId, int productId, CancellationToken ct = default) =>
        db.MedicationReminders.AnyAsync(r => r.UserId == userId && r.ProductId == productId, ct);

    public Task<IReadOnlyList<ReminderView>> GetForUserAsync(int userId, CancellationToken ct = default) =>
        QueryAsync(db.MedicationReminders.Where(r => r.UserId == userId), r => r.NextRemindAt, int.MaxValue, ct);

    public Task<IReadOnlyList<ReminderView>> GetDueAsync(DateTime now, int limit, CancellationToken ct = default) =>
        QueryAsync(db.MedicationReminders.Where(r => r.IsActive && r.NextRemindAt <= now), r => r.NextRemindAt, limit, ct);

    public void Remove(MedicationReminder reminder) => db.MedicationReminders.Remove(reminder);

    private async Task<IReadOnlyList<ReminderView>> QueryAsync(
        IQueryable<MedicationReminder> reminders,
        System.Linq.Expressions.Expression<Func<MedicationReminder, DateTime>> orderBy,
        int limit,
        CancellationToken ct)
    {
        var rows = await reminders
            .OrderBy(orderBy)
            .Take(limit)
            .Join(db.Products, r => r.ProductId, p => p.Id, (r, p) => new { Reminder = r, ProductName = p.Name })
            .ToListAsync(ct);
        return rows.Select(x => new ReminderView(x.Reminder, x.ProductName)).ToList();
    }
}
