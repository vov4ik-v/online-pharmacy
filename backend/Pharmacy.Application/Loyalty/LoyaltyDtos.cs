using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty;

public record LoyaltyRulesDto(
    CustomerCategory Category,
    string CategoryName,
    string DiscountDescription,
    decimal BonusAccrualRate,
    decimal MaxRedeemShare,
    decimal CourierFee,
    decimal? FreeDeliveryFrom);

public record BonusTransactionDto(
    int Id,
    BonusTransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    string Description,
    DateTime CreatedAt);

public record LoyaltyCardDto(
    string CardNumber,
    decimal BonusBalance,
    DateTime IssuedAt,
    LoyaltyRulesDto Rules,
    IReadOnlyList<BonusTransactionDto> RecentTransactions);
