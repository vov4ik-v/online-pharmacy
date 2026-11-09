using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Users;

namespace Pharmacy.Domain.Carts;

public class Cart : Entity
{
    public const int MaxQuantityPerItem = 10;
    public const int MaxDistinctItems = 30;

    private readonly List<CartItem> _items = [];

    private Cart()
    {
    }

    public int UserId { get; private set; }
    public User? User { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<CartItem> Items => _items;

    public int TotalQuantity => _items.Sum(i => i.Quantity);

    public bool IsEmpty => _items.Count == 0;

    public static Cart CreateFor(int userId)
    {
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        return new Cart { UserId = userId, UpdatedAt = DateTime.UtcNow };
    }

    public CartItem AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        EnsureValidQuantity(quantity);

        var item = FindItem(product.Id);
        if (item is null)
        {
            if (_items.Count >= MaxDistinctItems)
                throw new DomainException($"У кошику може бути не більше {MaxDistinctItems} різних товарів.");
            item = new CartItem(product, quantity);
            _items.Add(item);
        }
        else
        {
            var newQuantity = item.Quantity + quantity;
            EnsureValidQuantity(newQuantity);
            item.SetQuantity(newQuantity);
        }

        Touch();
        return item;
    }

    public void ChangeQuantity(int productId, int quantity)
    {
        EnsureValidQuantity(quantity);
        var item = FindItem(productId) ?? throw new DomainException("Цього товару немає в кошику.");
        item.SetQuantity(quantity);
        Touch();
    }

    public void RemoveItem(int productId)
    {
        var item = FindItem(productId) ?? throw new DomainException("Цього товару немає в кошику.");
        _items.Remove(item);
        Touch();
    }

    public void Clear()
    {
        _items.Clear();
        Touch();
    }

    public CartItem? FindItem(int productId) => _items.FirstOrDefault(i => i.ProductId == productId);

    private static void EnsureValidQuantity(int quantity)
    {
        if (quantity is < 1 or > MaxQuantityPerItem)
            throw new DomainException($"Кількість одного товару має бути від 1 до {MaxQuantityPerItem}.");
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
