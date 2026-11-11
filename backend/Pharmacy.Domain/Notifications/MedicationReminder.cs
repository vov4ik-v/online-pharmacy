using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Notifications;

public class MedicationReminder : Entity
{
    public const int MinIntervalDays = 1;
    public const int MaxIntervalDays = 180;

    private MedicationReminder()
    {
    }

    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public int IntervalDays { get; private set; }
    public string? Note { get; private set; }
    public DateTime NextRemindAt { get; private set; }
    public DateTime? LastSentAt { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static MedicationReminder Create(int userId, int productId, int intervalDays, DateTime firstRemindAt, string? note)
    {
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        if (productId <= 0) throw new ArgumentOutOfRangeException(nameof(productId));
        var reminder = new MedicationReminder
        {
            UserId = userId,
            ProductId = productId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        reminder.Update(intervalDays, firstRemindAt, note);
        return reminder;
    }

    public void Update(int intervalDays, DateTime nextRemindAt, string? note)
    {
        if (intervalDays is < MinIntervalDays or > MaxIntervalDays)
            throw new DomainException($"Інтервал нагадування має бути від {MinIntervalDays} до {MaxIntervalDays} днів.");
        IntervalDays = intervalDays;
        NextRemindAt = nextRemindAt;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }

    public bool IsDue(DateTime now) => IsActive && NextRemindAt <= now;

    public void MarkSent(DateTime now)
    {
        LastSentAt = now;
        var next = NextRemindAt;
        while (next <= now) next = next.AddDays(IntervalDays);
        NextRemindAt = next;
    }

    public void Pause() => IsActive = false;

    public void Resume(DateTime now)
    {
        IsActive = true;
        if (NextRemindAt < now) NextRemindAt = now.AddDays(IntervalDays);
    }
}
