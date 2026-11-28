using Pharmacy.Application.Common.Exceptions;

namespace Pharmacy.Application.Loyalty;

public class LoyaltyService(ILoyaltyRepository cards) : ILoyaltyService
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
            ToRules(LoyaltyRules.For(card.Category)),
            transactions);
    }

    public IReadOnlyList<LoyaltyRulesDto> GetAllRules() =>
        LoyaltyRules.All.Select(ToRules).ToList();

    private static LoyaltyRulesDto ToRules(LoyaltyRule rule) => new(
        rule.Category,
        rule.DisplayName,
        rule.DiscountDescription,
        rule.AccrualRate,
        rule.MaxRedeemShare,
        rule.CourierFee,
        rule.FreeDeliveryFrom);
}
