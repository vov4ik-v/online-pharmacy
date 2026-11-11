using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications;

public record NotificationDto(
    int Id,
    NotificationType Type,
    string Title,
    string Message,
    string? Link,
    bool IsRead,
    DateTime CreatedAt);

public record NotificationPageDto(PagedResult<NotificationDto> Items, int UnreadCount);

public interface INotificationService
{
    Task<NotificationPageDto> GetAsync(int userId, bool unreadOnly, int page, int pageSize, CancellationToken ct = default);
    Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);
    Task<NotificationDto> MarkReadAsync(int userId, int id, CancellationToken ct = default);
    Task<int> MarkAllReadAsync(int userId, CancellationToken ct = default);
}

public class NotificationService(INotificationRepository notifications, IUnitOfWork unitOfWork) : INotificationService
{
    public async Task<NotificationPageDto> GetAsync(int userId, bool unreadOnly, int page, int pageSize, CancellationToken ct = default)
    {
        var result = await notifications.GetForUserAsync(userId, unreadOnly, page, pageSize, ct);
        var unread = await notifications.CountUnreadAsync(userId, ct);
        return new NotificationPageDto(
            new PagedResult<NotificationDto>(result.Items.Select(ToDto).ToList(), result.Page, result.PageSize, result.TotalCount),
            unread);
    }

    public Task<int> CountUnreadAsync(int userId, CancellationToken ct = default) =>
        notifications.CountUnreadAsync(userId, ct);

    public async Task<NotificationDto> MarkReadAsync(int userId, int id, CancellationToken ct = default)
    {
        var notification = await notifications.GetAsync(userId, id, ct)
            ?? throw new NotFoundException("Сповіщення не знайдено.");
        notification.MarkRead();
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(notification);
    }

    public Task<int> MarkAllReadAsync(int userId, CancellationToken ct = default) =>
        notifications.MarkAllReadAsync(userId, ct);

    private static NotificationDto ToDto(Notification n) =>
        new(n.Id, n.Type, n.Title, n.Message, n.Link, n.IsRead, n.CreatedAt);
}
