using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Orders.Validation;

public record CheckoutIssue(string Code, string Message, int? ProductId = null);

public class CheckoutContext(
    int userId,
    Cart? cart,
    IDeliveryStrategy delivery,
    DeliveryRequest deliveryRequest,
    Prescription? prescription,
    decimal goodsTotal,
    decimal bonusesRequested,
    decimal bonusBalance,
    DateOnly today)
{
    private readonly List<CheckoutIssue> _issues = [];

    public int UserId { get; } = userId;
    public Cart? Cart { get; } = cart;
    public IDeliveryStrategy Delivery { get; } = delivery;
    public DeliveryRequest DeliveryRequest { get; } = deliveryRequest;
    public Prescription? Prescription { get; } = prescription;
    public decimal GoodsTotal { get; } = goodsTotal;
    public decimal BonusesRequested { get; } = bonusesRequested;
    public decimal BonusBalance { get; } = bonusBalance;
    public DateOnly Today { get; } = today;

    public DeliveryInfo? DeliveryInfo { get; set; }

    public IReadOnlyList<CheckoutIssue> Issues => _issues;
    public bool IsValid => _issues.Count == 0;

    public void AddIssue(string code, string message, int? productId = null) =>
        _issues.Add(new CheckoutIssue(code, message, productId));
}
