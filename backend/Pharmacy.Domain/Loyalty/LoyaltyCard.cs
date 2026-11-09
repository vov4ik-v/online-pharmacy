using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Loyalty;

public class LoyaltyCard : Entity
{
    public const string NumberPrefix = "29";
    public const int NumberLength = 13;

    private readonly List<BonusTransaction> _transactions = [];

    private LoyaltyCard()
    {
    }

    public int UserId { get; private set; }
    public string CardNumber { get; private set; } = string.Empty;
    public CustomerCategory Category { get; private set; }
    public decimal BonusBalance { get; private set; }
    public DateTime IssuedAt { get; private set; }

    public IReadOnlyCollection<BonusTransaction> Transactions => _transactions;

    public static LoyaltyCard Issue(CustomerCategory category = CustomerCategory.Regular) => new()
    {
        CardNumber = GenerateNumber(),
        Category = category,
        IssuedAt = DateTime.UtcNow
    };

    public void ChangeCategory(CustomerCategory category) => Category = category;

    public BonusTransaction Accrue(decimal amount, string description, int? orderId = null)
    {
        amount = Normalize(amount);
        BonusBalance += amount;
        return Record(BonusTransactionType.Accrual, amount, description, orderId);
    }

    public BonusTransaction Redeem(decimal amount, string description, int? orderId = null)
    {
        amount = Normalize(amount);
        if (amount > BonusBalance)
            throw new DomainException($"Недостатньо бонусів: на картці {BonusBalance:0.##}, потрібно {amount:0.##}.");
        BonusBalance -= amount;
        return Record(BonusTransactionType.Redemption, -amount, description, orderId);
    }

    private BonusTransaction Record(BonusTransactionType type, decimal amount, string description, int? orderId)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Опис операції не може бути порожнім.", nameof(description));
        var transaction = new BonusTransaction(type, amount, BonusBalance, description.Trim(), orderId);
        _transactions.Add(transaction);
        return transaction;
    }

    private static decimal Normalize(decimal amount)
    {
        amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (amount <= 0) throw new DomainException("Кількість бонусів має бути додатною.");
        return amount;
    }

    private static string GenerateNumber()
    {
        var digits = new char[NumberLength - NumberPrefix.Length];
        for (var i = 0; i < digits.Length; i++) digits[i] = (char)('0' + Random.Shared.Next(10));
        return NumberPrefix + new string(digits);
    }
}
