using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Orders;

public class OrderItem : Entity, IPrototype<OrderItem>
{
    private OrderItem()
    {
    }

    public OrderItem(Product product, int quantity, decimal discount)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (quantity <= 0) throw new DomainException("Кількість товару має бути додатною.");
        if (discount < 0 || discount > product.Price * quantity) throw new DomainException("Некоректна знижка позиції.");

        ProductId = product.Id;
        ProductName = product.Name;
        UnitPrice = product.Price;
        Quantity = quantity;
        Discount = discount;
        RequiresPrescription = product.RequiresPrescription;
    }

    public int OrderId { get; private set; }
    public int ProductId { get; private set; }
    public Product? Product { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal Discount { get; private set; }
    public bool RequiresPrescription { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity - Discount;

    public OrderItem Clone() => new()
    {
        ProductId = ProductId,
        ProductName = ProductName,
        UnitPrice = UnitPrice,
        Quantity = Quantity,
        Discount = Discount,
        RequiresPrescription = RequiresPrescription
    };
}
