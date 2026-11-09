namespace Pharmacy.Application.Loyalty.Policies;

public interface IDiscountPolicy
{
    string Description { get; }

    decimal GetDiscountRate(PriceLine line);

    decimal CalculateDiscount(PriceLine line) =>
        Math.Round(line.Total * GetDiscountRate(line), 2, MidpointRounding.AwayFromZero);
}
