using Pharmacy.Application.Loyalty;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Delivery;

public interface IDeliveryStrategy
{
    DeliveryMethod Method { get; }
    string DisplayName { get; }

    decimal CalculateFee(decimal goodsTotal, LoyaltyRule loyalty);
    DeliveryEstimate Estimate(DateTime now);
    int GetAvailableQuantity(Product product, int? pharmacyId);
    Task<DeliveryInfo> CreateDeliveryInfoAsync(DeliveryRequest request, CancellationToken ct = default);
}
