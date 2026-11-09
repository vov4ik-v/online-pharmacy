using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public class OrderBuilder(IOrderNumberGenerator numbers)
{
    private readonly List<OrderItem> _items = [];
    private int? _userId;
    private CustomerCategory _category = CustomerCategory.Regular;
    private DeliveryInfo? _delivery;
    private int? _prescriptionId;
    private string? _comment;
    private decimal _deliveryFee;
    private decimal _bonusesRedeemed;
    private decimal _bonusesToAccrue;
    private PaymentMethod? _paymentMethod;

    public OrderBuilder ForCustomer(int userId, CustomerCategory category)
    {
        _userId = userId;
        _category = category;
        return this;
    }

    public OrderBuilder AddItem(Product product, int quantity, decimal discount = 0m)
    {
        _items.Add(new OrderItem(product, quantity, discount));
        return this;
    }

    public OrderBuilder FromCart(Cart cart, IDiscountPolicy discountPolicy)
    {
        foreach (var item in cart.Items)
        {
            var product = item.Product ?? throw new InvalidOperationException("Товар позиції кошика не завантажено.");
            var line = new PriceLine(product.Id, product.Price, item.Quantity, product.IsSocial);
            AddItem(product, item.Quantity, discountPolicy.CalculateDiscount(line));
        }
        return this;
    }

    public OrderBuilder WithCourierDelivery(string city, string address, string recipientName, string recipientPhone)
    {
        _delivery = DeliveryInfo.Courier(city, address, recipientName, recipientPhone);
        return this;
    }

    public OrderBuilder WithPickup(int pharmacyId, string recipientName, string recipientPhone)
    {
        _delivery = DeliveryInfo.Pickup(pharmacyId, recipientName, recipientPhone);
        return this;
    }

    public OrderBuilder WithDelivery(DeliveryInfo delivery)
    {
        _delivery = delivery;
        return this;
    }

    public OrderBuilder WithPrescription(int? prescriptionId)
    {
        _prescriptionId = prescriptionId;
        return this;
    }

    public OrderBuilder WithComment(string? comment)
    {
        _comment = comment;
        return this;
    }

    public OrderBuilder WithCharges(decimal deliveryFee, decimal bonusesRedeemed, decimal bonusesToAccrue)
    {
        _deliveryFee = deliveryFee;
        _bonusesRedeemed = bonusesRedeemed;
        _bonusesToAccrue = bonusesToAccrue;
        return this;
    }

    public OrderBuilder PayWith(PaymentMethod method)
    {
        _paymentMethod = method;
        return this;
    }

    public decimal ItemsTotal => _items.Sum(i => i.LineTotal);

    public Order Build()
    {
        if (_userId is not { } userId) throw new InvalidOperationException("Не вказано клієнта замовлення.");
        if (_delivery is null) throw new DomainException("Оберіть спосіб доставки.");
        if (_items.Count == 0) throw new DomainException("Замовлення не може бути порожнім.");

        var order = Order.Create(numbers.Next(), userId, _category, _delivery, _items, _prescriptionId, _comment);
        order.ApplyCharges(_deliveryFee, _bonusesRedeemed, _bonusesToAccrue);
        if (_paymentMethod is { } method) order.AttachPayment(method);
        return order;
    }
}
