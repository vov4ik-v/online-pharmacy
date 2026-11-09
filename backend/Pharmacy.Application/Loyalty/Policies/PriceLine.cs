namespace Pharmacy.Application.Loyalty.Policies;

public record PriceLine(int ProductId, decimal UnitPrice, int Quantity, bool IsSocial)
{
    public decimal Total => UnitPrice * Quantity;
}
