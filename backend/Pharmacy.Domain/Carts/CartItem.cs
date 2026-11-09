using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Carts;

public class CartItem : Entity
{
    private CartItem()
    {
    }

    internal CartItem(Product product, int quantity)
    {
        Product = product;
        ProductId = product.Id;
        Quantity = quantity;
        AddedAt = DateTime.UtcNow;
    }

    public int CartId { get; private set; }
    public int ProductId { get; private set; }
    public Product? Product { get; private set; }
    public int Quantity { get; private set; }
    public DateTime AddedAt { get; private set; }

    internal void SetQuantity(int quantity) => Quantity = quantity;
}
