using Pharmacy.Application.Common;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications;

public interface INotificationRepository
{
    Task AddAsync(Notification notification, CancellationToken ct = default);
    Task<PagedResult<Notification>> GetForUserAsync(int userId, bool unreadOnly, int page, int pageSize, CancellationToken ct = default);
    Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);
    Task<Notification?> GetAsync(int userId, int id, CancellationToken ct = default);
    Task<int> MarkAllReadAsync(int userId, CancellationToken ct = default);
}
