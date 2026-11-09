using Pharmacy.Application.Catalog;
using Pharmacy.Application.Loyalty.Factories;
using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Pricing;

public record PricingRequest(
    IReadOnlyList<PriceLine> Lines,
    CustomerCategory Category,
    decimal BonusesRequested = 0m,
    decimal BonusBalance = 0m);

public interface IPricingService
{
    Task<PriceBreakdown> CalculateAsync(PricingRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ActivePromotion>> GetActivePromotionsAsync(CancellationToken ct = default);
}

public class PricingService(
    IPromotionRepository promotions,
    ICatalogRepository catalog,
    ILoyaltyPolicyFactoryProvider loyaltyFactories,
    TimeProvider clock) : IPricingService
{
    public async Task<PriceBreakdown> CalculateAsync(PricingRequest request, CancellationToken ct = default)
    {
        var factory = loyaltyFactories.GetFactory(request.Category);

        IPriceCalculator calculator = new BasePriceCalculator();
        calculator = new PromotionPriceDecorator(calculator, await GetActivePromotionsAsync(ct));
        calculator = new LoyaltyDiscountDecorator(calculator, factory.CreateDiscountPolicy());
        if (request.BonusesRequested > 0)
            calculator = new BonusRedemptionDecorator(
                calculator, factory.CreateBonusPolicy(), request.BonusesRequested, request.BonusBalance);

        return calculator.Calculate(request.Lines);
    }

    public async Task<IReadOnlyList<ActivePromotion>> GetActivePromotionsAsync(CancellationToken ct = default)
    {
        var active = await promotions.GetActiveAsync(clock.GetUtcNow().UtcDateTime, ct);
        if (active.Count == 0) return [];

        var categories = active.Any(p => p.CategoryId is not null)
            ? Flatten(await catalog.GetCategoryTreeAsync(ct)).ToDictionary(c => c.Id)
            : [];

        var result = new List<ActivePromotion>();
        foreach (var p in active)
        {
            IReadOnlySet<int>? categoryIds = null;
            if (p.CategoryId is { } categoryId)
            {
                if (!categories.TryGetValue(categoryId, out var category)) continue;
                categoryIds = category.GetSubtreeIds().ToHashSet();
            }
            result.Add(new ActivePromotion(
                p.Id, p.Title, p.Description, p.DiscountPercent, p.ProductId, categoryIds, p.EndsAt));
        }
        return result;
    }

    private static IEnumerable<Category> Flatten(IEnumerable<Category> roots) =>
        roots.SelectMany(c => Flatten(c.Children).Prepend(c));
}
