using Pharmacy.Domain.Catalog;

namespace Pharmacy.Domain.Pharmacies;

/// <summary>
/// Залишок товару в конкретній аптеці.
/// Reserved: кількість, заброньована під самовивіз і ще не видана.
/// </summary>
public class Stock
{
    public int PharmacyId { get; set; }
    public PharmacyStore? Pharmacy { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }
    public int Reserved { get; set; }

    public int Available => Quantity - Reserved;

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
}
