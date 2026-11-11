using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders.States;
using Pharmacy.Domain.Prescriptions;
using Pharmacy.Domain.Users;

namespace Pharmacy.Domain.Orders;

public class Order : Entity, IPrototype<Order>
{
    private readonly List<OrderItem> _items = [];
    private readonly List<OrderStatusChange> _history = [];
    private int? _actorUserId;
    private string? _actorComment;

    private Order()
    {
    }

    public string Number { get; private set; } = string.Empty;
    public int UserId { get; private set; }
    public User? User { get; private set; }
    public OrderStatus Status { get; private set; }
    public CustomerCategory CustomerCategory { get; private set; }
    public DeliveryInfo Delivery { get; private set; } = null!;
    public int? PrescriptionId { get; private set; }
    public Prescription? Prescription { get; private set; }
    public string? Comment { get; private set; }
    public string? CancellationReason { get; private set; }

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
    public IReadOnlyCollection<OrderStatusChange> History => _history;

    public OrderState State => OrderStates.For(Status);
    public IReadOnlyList<OrderAction> AvailableActions => State.AvailableActions(this);
    public bool CustomerCanCancel => State.CustomerCanCancel;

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
        order._history.Add(new OrderStatusChange(null, OrderStatus.New, userId, null));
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

    public bool IsDraft => string.IsNullOrEmpty(Number);

    public Order Clone()
    {
        var copy = new Order
        {
            UserId = UserId,
            CustomerCategory = CustomerCategory,
            Delivery = Delivery.Clone(),
            PrescriptionId = PrescriptionId,
            Comment = Comment,
            Status = OrderStatus.New,
            Subtotal = Subtotal,
            Discount = Discount,
            Total = Subtotal - Discount,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        copy._items.AddRange(_items.Select(i => i.Clone()));
        return copy;
    }

    public void Confirm(int actorUserId) => Run(actorUserId, null, () => State.Confirm(this));

    public void StartAssembling(int actorUserId) => Run(actorUserId, null, () => State.StartAssembling(this));

    public void Ship(int actorUserId) => Run(actorUserId, null, () => State.Ship(this));

    public void MarkDelivered(int actorUserId) => Run(actorUserId, null, () => State.MarkDelivered(this));

    public void MarkReadyForPickup(int actorUserId) => Run(actorUserId, null, () => State.MarkReadyForPickup(this));

    public void Complete(int actorUserId) => Run(actorUserId, null, () => State.Complete(this));

    public void Cancel(int actorUserId, string reason, bool byCustomer)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("Вкажіть причину скасування.");
        if (byCustomer && !CustomerCanCancel)
            throw new DomainException($"Замовлення у статусі «{OrderStates.DisplayName(Status)}» вже не можна скасувати самостійно.");
        Run(actorUserId, reason, () => State.Cancel(this));
        CancellationReason = reason.Trim();
    }

    public void Apply(OrderAction action, int actorUserId, string? comment = null)
    {
        switch (action)
        {
            case OrderAction.Confirm: Confirm(actorUserId); break;
            case OrderAction.StartAssembling: StartAssembling(actorUserId); break;
            case OrderAction.Ship: Ship(actorUserId); break;
            case OrderAction.MarkDelivered: MarkDelivered(actorUserId); break;
            case OrderAction.MarkReadyForPickup: MarkReadyForPickup(actorUserId); break;
            case OrderAction.Complete: Complete(actorUserId); break;
            case OrderAction.Cancel: Cancel(actorUserId, comment ?? string.Empty, byCustomer: false); break;
            default: throw new ArgumentOutOfRangeException(nameof(action));
        }
    }

    internal void MoveTo(OrderStatus status)
    {
        _history.Add(new OrderStatusChange(Status, status, _actorUserId, _actorComment));
        Status = status;
        Touch();
    }

    private void Run(int actorUserId, string? comment, Action transition)
    {
        _actorUserId = actorUserId;
        _actorComment = comment;
        try
        {
            transition();
        }
        finally
        {
            _actorUserId = null;
            _actorComment = null;
        }
    }

    internal void Touch() => UpdatedAt = DateTime.UtcNow;
}
