using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Notifications;

public class Notification : Entity
{
    private Notification()
    {
    }

    public int UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public string? Link { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    public static Notification Create(int userId, NotificationType type, string title, string message, string? link = null)
    {
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Заголовок обов'язковий.", nameof(title));
        if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Текст обов'язковий.", nameof(message));

        return new Notification
        {
            UserId = userId,
            Type = type,
            Title = title.Trim(),
            Message = message.Trim(),
            Link = string.IsNullOrWhiteSpace(link) ? null : link.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkRead()
    {
        if (IsRead) return;
        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }
}
