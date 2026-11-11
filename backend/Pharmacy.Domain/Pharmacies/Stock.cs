using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Pharmacies;

public class Stock
{
    public int PharmacyId { get; set; }
    public PharmacyStore? Pharmacy { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }
    public int Reserved { get; set; }

    public const int LowStockThreshold = 5;

    public static Stock Create(int pharmacyId, int productId, int quantity)
    {
        if (quantity < 0) throw new DomainException("Кількість не може бути від'ємною.");
        return new Stock { PharmacyId = pharmacyId, ProductId = productId, Quantity = quantity };
    }

    public int Available => Quantity - Reserved;

    public bool IsLow => Available <= LowStockThreshold;

    public void SetQuantity(int quantity)
    {
        if (quantity < 0) throw new DomainException("Кількість не може бути від'ємною.");
        if (quantity < Reserved)
            throw new DomainException($"Не можна встановити менше, ніж заброньовано ({Reserved} шт.).");
        Quantity = quantity;
    }

    public bool IsAvailable(int amount = 1) => Available >= amount;

    public void Reserve(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!IsAvailable(amount))
            throw new InvalidOperationException($"Недостатньо товару: доступно {Available}, потрібно {amount}.");
        Reserved += amount;
    }

    public void ReleaseReservation(int amount)
    {
        if (amount <= 0 || amount > Reserved) throw new ArgumentOutOfRangeException(nameof(amount));
        Reserved -= amount;
    }

    public void ConsumeReserved(int amount)
    {
        if (amount <= 0 || amount > Reserved) throw new ArgumentOutOfRangeException(nameof(amount));
        Reserved -= amount;
        Quantity -= amount;
    }

    public void WriteOff(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!IsAvailable(amount))
            throw new InvalidOperationException($"Недостатньо товару: доступно {Available}, потрібно {amount}.");
        Quantity -= amount;
    }
}
