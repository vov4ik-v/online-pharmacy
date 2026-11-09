namespace Pharmacy.Application.Loyalty.Policies;

public class PercentBonusPolicy : IBonusPolicy
{
    public PercentBonusPolicy(decimal accrualRate, decimal maxRedeemShare)
    {
        if (accrualRate is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(accrualRate));
        if (maxRedeemShare is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(maxRedeemShare));
        AccrualRate = accrualRate;
        MaxRedeemShare = maxRedeemShare;
    }

    public decimal AccrualRate { get; }
    public decimal MaxRedeemShare { get; }

    public decimal CalculateAccrual(decimal paidAmount) =>
        paidAmount <= 0 ? 0m : Math.Round(paidAmount * AccrualRate, 2, MidpointRounding.ToZero);

    public decimal GetMaxRedeemable(decimal orderTotal, decimal balance) =>
        orderTotal <= 0
            ? 0m
            : Math.Min(Math.Max(balance, 0m), Math.Round(orderTotal * MaxRedeemShare, 2, MidpointRounding.ToZero));
}
