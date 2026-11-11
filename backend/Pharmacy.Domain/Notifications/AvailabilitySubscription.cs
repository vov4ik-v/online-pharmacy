using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Notifications;

public class AvailabilitySubscription : Entity
{
    private AvailabilitySubscription()
    {
    }

    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public int? PharmacyId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? NotifiedAt { get; private set; }

    public bool IsActive => NotifiedAt is null;

    public static AvailabilitySubscription Create(int userId, int productId, int? pharmacyId)
    {
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        if (productId <= 0) throw new ArgumentOutOfRangeException(nameof(productId));
        return new AvailabilitySubscription
        {
            UserId = userId,
            ProductId = productId,
            PharmacyId = pharmacyId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool Matches(int productId, int pharmacyId) =>
        IsActive && ProductId == productId && (PharmacyId is null || PharmacyId == pharmacyId);

    public void MarkNotified() => NotifiedAt ??= DateTime.UtcNow;
}
