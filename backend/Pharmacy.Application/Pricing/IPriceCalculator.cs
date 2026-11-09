using Pharmacy.Application.Loyalty.Policies;

namespace Pharmacy.Application.Pricing;

public interface IPriceCalculator
{
    PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines);
}

public class BasePriceCalculator : IPriceCalculator
{
    public PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines) =>
        new(lines.Select(l => new LinePrice(l)).ToList());
}

public abstract class PriceCalculatorDecorator(IPriceCalculator inner) : IPriceCalculator
{
    public virtual PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines) => inner.Calculate(lines);

    protected static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
