using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Subscriptions;

public record SubscriptionView(
    AvailabilitySubscription Subscription,
    string ProductName,
    string? PharmacyName);

public interface ISubscriptionRepository
{
    Task AddAsync(AvailabilitySubscription subscription, CancellationToken ct = default);
    Task<AvailabilitySubscription?> FindActiveAsync(int userId, int productId, int? pharmacyId, CancellationToken ct = default);
    Task<AvailabilitySubscription?> GetAsync(int userId, int id, CancellationToken ct = default);
    Task<IReadOnlyList<SubscriptionView>> GetActiveForUserAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<AvailabilitySubscription>> GetActiveForProductAsync(int productId, CancellationToken ct = default);
    void Remove(AvailabilitySubscription subscription);
}
