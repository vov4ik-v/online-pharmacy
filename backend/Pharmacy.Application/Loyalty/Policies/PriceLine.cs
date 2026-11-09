namespace Pharmacy.Application.Loyalty.Policies;

public record PriceLine(int ProductId, decimal UnitPrice, int Quantity, bool IsSocial, int CategoryId = 0)
{
    public decimal Total => UnitPrice * Quantity;
}
