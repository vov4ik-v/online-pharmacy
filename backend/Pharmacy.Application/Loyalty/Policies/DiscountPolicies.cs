namespace Pharmacy.Application.Loyalty.Policies;

public class NoDiscountPolicy : IDiscountPolicy
{
    public string Description => "Без знижки, лише бонуси";

    public decimal GetDiscountRate(PriceLine line) => 0m;
}

public class SocialProductsDiscountPolicy(decimal rate) : IDiscountPolicy
{
    public string Description => $"Знижка {rate * 100:0}% на соціальні препарати";

    public decimal GetDiscountRate(PriceLine line) => line.IsSocial ? rate : 0m;
}

public class AllProductsDiscountPolicy(decimal rate) : IDiscountPolicy
{
    public string Description => $"Знижка {rate * 100:0}% на всі товари";

    public decimal GetDiscountRate(PriceLine line) => rate;
}
