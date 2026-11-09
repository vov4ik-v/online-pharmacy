namespace Pharmacy.Application.Loyalty;

public interface ILoyaltyService
{
    Task<LoyaltyCardDto> GetMyCardAsync(int userId, CancellationToken ct = default);
    IReadOnlyList<LoyaltyRulesDto> GetAllRules();
}
