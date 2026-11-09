using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Delivery;

public class PickupDeliveryStrategy(IPharmacyRepository pharmacies) : IDeliveryStrategy
{
    private static readonly TimeSpan PreparationTime = TimeSpan.FromHours(2);

    public DeliveryMethod Method => DeliveryMethod.Pickup;
    public string DisplayName => "Самовивіз з аптеки";

    public decimal CalculateFee(decimal goodsTotal, IDeliveryFeePolicy feePolicy) => 0m;

    public DeliveryEstimate Estimate(DateTime now) =>
        new("Буде готове до видачі протягом 2 годин", now.Add(PreparationTime));

    public int GetAvailableQuantity(Product product, int? pharmacyId) =>
        pharmacyId is { } id
            ? Math.Max(product.Stocks.FirstOrDefault(s => s.PharmacyId == id)?.Available ?? 0, 0)
            : 0;

    public async Task<DeliveryInfo> CreateDeliveryInfoAsync(DeliveryRequest request, CancellationToken ct = default)
    {
        if (request.PharmacyId is not { } pharmacyId) throw new DomainException("Оберіть аптеку для самовивозу.");
        _ = await pharmacies.GetByIdAsync(pharmacyId, ct)
            ?? throw new NotFoundException($"Аптеку з id {pharmacyId} не знайдено.");
        return DeliveryInfo.Pickup(pharmacyId, request.RecipientName, request.RecipientPhone);
    }
}
