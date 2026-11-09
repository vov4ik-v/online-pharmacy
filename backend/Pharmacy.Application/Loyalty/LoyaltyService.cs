using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Loyalty.Factories;

namespace Pharmacy.Application.Loyalty;

public class LoyaltyService(ILoyaltyRepository cards, ILoyaltyPolicyFactoryProvider factories) : ILoyaltyService
{
    private const int RecentTransactions = 50;

    public async Task<LoyaltyCardDto> GetMyCardAsync(int userId, CancellationToken ct = default)
    {
        var card = await cards.GetByUserIdAsync(userId, RecentTransactions, ct)
            ?? throw new NotFoundException("У вас ще немає картки лояльності.");

        var transactions = card.Transactions
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Select(t => new BonusTransactionDto(t.Id, t.Type, t.Amount, t.BalanceAfter, t.Description, t.CreatedAt))
            .ToList();

        return new LoyaltyCardDto(
            card.CardNumber,
            card.BonusBalance,
            card.IssuedAt,
            ToRules(factories.GetFactory(card.Category)),
            transactions);
    }

    public IReadOnlyList<LoyaltyRulesDto> GetAllRules() =>
        factories.All.OrderBy(f => f.Category).Select(ToRules).ToList();

    private static LoyaltyRulesDto ToRules(ILoyaltyPolicyFactory factory)
    {
        var discount = factory.CreateDiscountPolicy();
        var bonus = factory.CreateBonusPolicy();
        var delivery = factory.CreateDeliveryFeePolicy();

        return new LoyaltyRulesDto(
            factory.Category,
            factory.DisplayName,
            discount.Description,
            bonus.AccrualRate,
            bonus.MaxRedeemShare,
            delivery.BaseFee,
            delivery.FreeDeliveryFrom);
    }
}
