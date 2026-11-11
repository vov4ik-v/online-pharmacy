using Microsoft.Extensions.Logging;
using Pharmacy.Application.Common;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Reminders;

public interface IReminderProcessor
{
    Task<int> ProcessDueAsync(CancellationToken ct = default);
}

public class ReminderProcessor(
    IReminderRepository reminders,
    INotificationDispatcher dispatcher,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    ILogger<ReminderProcessor> logger) : IReminderProcessor
{
    private const int BatchSize = 100;

    public async Task<int> ProcessDueAsync(CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var due = await reminders.GetDueAsync(now, BatchSize, ct);

        foreach (var (reminder, productName) in due)
        {
            var text = $"Час поповнити запас: «{productName}».";
            if (reminder.Note is { } note) text += $" {note}";

            await dispatcher.DispatchAsync(new NotificationMessage(
                reminder.UserId,
                NotificationType.MedicationReminder,
                "Нагадування про препарат",
                text,
                $"/products/{reminder.ProductId}"), ct);

            reminder.MarkSent(now);
        }

        if (due.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(ct);
            logger.LogInformation("Надіслано нагадувань: {Count}", due.Count);
        }
        return due.Count;
    }
}
