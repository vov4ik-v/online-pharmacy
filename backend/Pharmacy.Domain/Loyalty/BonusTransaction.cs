using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Loyalty;

public class BonusTransaction : Entity
{
    private BonusTransaction()
    {
    }

    internal BonusTransaction(BonusTransactionType type, decimal amount, decimal balanceAfter, string description, int? orderId)
    {
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        Description = description;
        OrderId = orderId;
        CreatedAt = DateTime.UtcNow;
    }

    public int LoyaltyCardId { get; private set; }
    public BonusTransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public int? OrderId { get; private set; }
    public DateTime CreatedAt { get; private set; }
}
