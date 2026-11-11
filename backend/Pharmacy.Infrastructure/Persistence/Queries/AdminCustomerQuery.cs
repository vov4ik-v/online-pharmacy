using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Admin.Marketing;
using Pharmacy.Application.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Queries;

public class AdminCustomerQuery(PharmacyDbContext db) : IAdminCustomerQuery
{
    public async Task<PagedResult<AdminCustomerDto>> SearchAsync(
        string? search, CustomerCategory? category, int page, int pageSize, CancellationToken ct = default)
    {
        var query = db.Users.AsNoTracking().Where(u => u.Role == UserRole.Customer);
        if (search is { } s)
        {
            var pattern = $"%{s}%";
            query = query.Where(u => EF.Functions.ILike(u.FullName, pattern) || EF.Functions.ILike(u.Email, pattern) ||
                                     (u.Phone != null && EF.Functions.ILike(u.Phone, pattern)));
        }
        if (category is { } c) query = query.Where(u => u.LoyaltyCard!.Category == c);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(u => u.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AdminCustomerDto(
                u.Id,
                u.Email,
                u.FullName,
                u.Phone,
                u.LoyaltyCard != null ? u.LoyaltyCard.CardNumber : null,
                u.LoyaltyCard != null ? u.LoyaltyCard.Category : null,
                u.LoyaltyCard != null ? u.LoyaltyCard.BonusBalance : 0m,
                db.Orders.Count(o => o.UserId == u.Id),
                db.Orders.Where(o => o.UserId == u.Id && o.Status != OrderStatus.Cancelled).Sum(o => (decimal?)o.Total) ?? 0m,
                u.CreatedAt))
            .ToListAsync(ct);
        return new PagedResult<AdminCustomerDto>(items, page, pageSize, total);
    }
}
