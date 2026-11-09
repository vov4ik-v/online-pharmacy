namespace Pharmacy.Application.Loyalty.Policies;

public interface IBonusPolicy
{
    decimal AccrualRate { get; }
    decimal MaxRedeemShare { get; }

    decimal CalculateAccrual(decimal paidAmount);
    decimal GetMaxRedeemable(decimal orderTotal, decimal balance);
}
