using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Prescriptions;
using Pharmacy.Domain.Users;

namespace Pharmacy.Domain.Orders;

public class Order : Entity
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
    }

    public string Number { get; private set; } = string.Empty;
    public int UserId { get; private set; }
    public User? User { get; private set; }
    public OrderStatus Status { get; internal set; }
    public CustomerCategory CustomerCategory { get; private set; }
    public DeliveryInfo Delivery { get; private set; } = null!;
    public int? PrescriptionId { get; private set; }
    public Prescription? Prescription { get; private set; }
    public string? Comment { get; private set; }

    public decimal Subtotal { get; private set; }
    public decimal Discount { get; private set; }
    public decimal DeliveryFee { get; private set; }
    public decimal BonusesRedeemed { get; private set; }
    public decimal BonusesToAccrue { get; private set; }
    public decimal Total { get; private set; }

    public Payment? Payment { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;

    public bool RequiresPrescription => _items.Any(i => i.RequiresPrescription);

    public static Order Create(
        string number,
        int userId,
        CustomerCategory category,
        DeliveryInfo delivery,
        IEnumerable<OrderItem> items,
        int? prescriptionId,
        string? comment)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Номер замовлення обов'язковий.", nameof(number));
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        ArgumentNullException.ThrowIfNull(delivery);

        var order = new Order
        {
            Number = number,
            UserId = userId,
            CustomerCategory = category,
            Delivery = delivery,
            PrescriptionId = prescriptionId,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
            Status = OrderStatus.New,
            CreatedAt = DateTime.UtcNow
        };
        order._items.AddRange(items);
        if (order._items.Count == 0) throw new DomainException("Замовлення не може бути порожнім.");
        if (order.RequiresPrescription && prescriptionId is null)
            throw new DomainException("Для рецептурних препаратів потрібен рецепт.");

        order.Subtotal = order._items.Sum(i => i.UnitPrice * i.Quantity);
        order.Discount = order._items.Sum(i => i.Discount);
        order.Total = order.Subtotal - order.Discount;
        order.Touch();
        return order;
    }

    public void ApplyCharges(decimal deliveryFee, decimal bonusesRedeemed, decimal bonusesToAccrue)
    {
        if (deliveryFee < 0 || bonusesRedeemed < 0 || bonusesToAccrue < 0)
            throw new DomainException("Суми не можуть бути від'ємними.");
        var goods = Subtotal - Discount;
        if (bonusesRedeemed > goods) throw new DomainException("Бонусами не можна оплатити більше за вартість товарів.");

        DeliveryFee = deliveryFee;
        BonusesRedeemed = bonusesRedeemed;
        BonusesToAccrue = bonusesToAccrue;
        Total = goods - bonusesRedeemed + deliveryFee;
        Touch();
    }

    public Payment AttachPayment(PaymentMethod method)
    {
        if (Payment is not null) throw new DomainException("Оплату для замовлення вже створено.");
        Payment = new Payment(method, Total);
        Touch();
        return Payment;
    }

    internal void Touch() => UpdatedAt = DateTime.UtcNow;
}
