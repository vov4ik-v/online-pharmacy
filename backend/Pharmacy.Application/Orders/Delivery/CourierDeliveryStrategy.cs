using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Delivery;

public class CourierDeliveryStrategy : IDeliveryStrategy
{
    public static readonly string[] SupportedCities = ["Львів"];
    private const int SameDayCutoffHour = 14;

    public DeliveryMethod Method => DeliveryMethod.Courier;
    public string DisplayName => "Кур'єрська доставка";

    public decimal CalculateFee(decimal goodsTotal, IDeliveryFeePolicy feePolicy) =>
        feePolicy.CalculateCourierFee(goodsTotal);

    public DeliveryEstimate Estimate(DateTime now) =>
        now.Hour < SameDayCutoffHour
            ? new DeliveryEstimate("Сьогодні до 21:00", now.Date.AddHours(21))
            : new DeliveryEstimate("Завтра до 21:00", now.Date.AddDays(1).AddHours(21));

    public int GetAvailableQuantity(Product product, int? pharmacyId) =>
        product.Stocks.Sum(s => Math.Max(s.Available, 0));

    public Task<DeliveryInfo> CreateDeliveryInfoAsync(DeliveryRequest request, CancellationToken ct = default)
    {
        var city = request.City?.Trim() ?? string.Empty;
        if (!SupportedCities.Contains(city, StringComparer.OrdinalIgnoreCase))
            throw new DomainException($"Кур'єрська доставка працює лише в містах: {string.Join(", ", SupportedCities)}.");

        return Task.FromResult(DeliveryInfo.Courier(
            SupportedCities.First(c => c.Equals(city, StringComparison.OrdinalIgnoreCase)),
            request.Address ?? string.Empty,
            request.RecipientName,
            request.RecipientPhone));
    }
}
