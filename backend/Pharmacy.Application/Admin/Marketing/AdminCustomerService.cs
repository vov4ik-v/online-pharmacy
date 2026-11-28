using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Loyalty;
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
}

public class AdminCustomerService(
    IAdminCustomerQuery query,
    ILoyaltyRepository cards,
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

    private async Task<LoyaltyCard> GetCardAsync(int userId, CancellationToken ct) =>
        await cards.GetByUserIdAsync(userId, ct: ct) ?? throw new NotFoundException("У клієнта немає бонусної картки.");
}
