using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Reminders;

public record ReminderView(MedicationReminder Reminder, string ProductName);

public interface IReminderRepository
{
    Task AddAsync(MedicationReminder reminder, CancellationToken ct = default);
    Task<MedicationReminder?> GetAsync(int userId, int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int userId, int productId, CancellationToken ct = default);
    Task<IReadOnlyList<ReminderView>> GetForUserAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<ReminderView>> GetDueAsync(DateTime now, int limit, CancellationToken ct = default);
    void Remove(MedicationReminder reminder);
}
