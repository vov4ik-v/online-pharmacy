namespace Pharmacy.Application.Loyalty.Policies;

public interface IDiscountPolicy
{
    string Description { get; }

    decimal GetDiscountRate(PriceLine line);
}
