using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Loyalty;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Admin.Marketing;

public record AdminCustomerDto(
    int Id,
    string Email,
    string FullName,
    string? Phone,
    string? CardNumber,
    CustomerCategory? Category,
    decimal BonusBalance,
    int OrdersCount,
    decimal OrdersTotal,
    DateTime CreatedAt);

public interface IAdminCustomerQuery
{
    Task<PagedResult<AdminCustomerDto>> SearchAsync(string? search, CustomerCategory? category, int page, int pageSize, CancellationToken ct = default);
}

public interface IAdminCustomerService
{
    Task<PagedResult<AdminCustomerDto>> SearchAsync(string? search, CustomerCategory? category, int page, int pageSize, CancellationToken ct = default);
    Task SetCategoryAsync(int userId, CustomerCategory category, CancellationToken ct = default);
    Task<decimal> AdjustBonusesAsync(int userId, decimal amount, string reason, CancellationToken ct = default);
}

public class AdminCustomerService(
    IAdminCustomerQuery query,
    ILoyaltyRepository cards,
    IDomainEventPublisher events,
    IUnitOfWork unitOfWork) : IAdminCustomerService
{
    public Task<PagedResult<AdminCustomerDto>> SearchAsync(
        string? search, CustomerCategory? category, int page, int pageSize, CancellationToken ct = default) =>
        query.SearchAsync(search, category, page, pageSize, ct);

    public async Task SetCategoryAsync(int userId, CustomerCategory category, CancellationToken ct = default)
    {
        var card = await GetCardAsync(userId, ct);
        card.ChangeCategory(category);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<decimal> AdjustBonusesAsync(int userId, decimal amount, string reason, CancellationToken ct = default)
    {
        if (amount == 0) throw new BusinessRuleException("Вкажіть ненульову кількість бонусів.");
        var card = await GetCardAsync(userId, ct);
        var description = $"Коригування адміністратором: {reason.Trim()}";
        try
        {
            if (amount > 0) card.Accrue(amount, description);
            else card.Redeem(-amount, description);
        }
        catch (DomainException e)
        {
            throw new BusinessRuleException(e.Message);
        }
        await unitOfWork.SaveChangesAsync(ct);

        if (amount > 0)
            await events.PublishAsync(new BonusAccruedEvent(userId, amount, card.BonusBalance, description, null), ct);
        return card.BonusBalance;
    }

    private async Task<LoyaltyCard> GetCardAsync(int userId, CancellationToken ct) =>
        await cards.GetByUserIdAsync(userId, ct: ct) ?? throw new NotFoundException("У клієнта немає бонусної картки.");
}
