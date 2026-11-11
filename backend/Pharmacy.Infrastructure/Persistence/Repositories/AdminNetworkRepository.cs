using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Admin.Network;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class AdminNetworkRepository(PharmacyDbContext db) : IAdminNetworkRepository
{
    private static readonly OrderStatus[] Closed = [OrderStatus.Completed, OrderStatus.Delivered, OrderStatus.Cancelled];

    public async Task<IReadOnlyList<AdminPharmacyDto>> GetPharmaciesAsync(CancellationToken ct = default) =>
        await db.Pharmacies
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new AdminPharmacyDto(
                p.Id, p.Name, p.City, p.Address, p.Phone, p.OpeningHours, p.Latitude, p.Longitude,
                db.Users.Count(u => u.PharmacyId == p.Id),
                p.Stocks.Count,
                db.Orders.Count(o => o.Delivery.PharmacyId == p.Id && !Closed.Contains(o.Status))))
            .ToListAsync(ct);

    public Task<PharmacyStore?> GetPharmacyAsync(int id, CancellationToken ct = default) =>
        db.Pharmacies.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddPharmacyAsync(PharmacyStore pharmacy, CancellationToken ct = default) =>
        await db.Pharmacies.AddAsync(pharmacy, ct);

    public void RemovePharmacy(PharmacyStore pharmacy) => db.Pharmacies.Remove(pharmacy);

    public async Task<bool> PharmacyInUseAsync(int id, CancellationToken ct = default) =>
        await db.Users.AnyAsync(u => u.PharmacyId == id, ct) ||
        await db.Orders.AnyAsync(o => o.Delivery.PharmacyId == id, ct);

    public async Task<IReadOnlyList<PharmacistDto>> GetPharmacistsAsync(CancellationToken ct = default) =>
        await db.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Pharmacist)
            .OrderBy(u => u.Pharmacy!.Name).ThenBy(u => u.FullName)
            .Select(u => new PharmacistDto(u.Id, u.Email, u.FullName, u.Phone, u.PharmacyId!.Value, u.Pharmacy!.Name))
            .ToListAsync(ct);

    public Task<User?> GetPharmacistAsync(int id, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id && u.Role == UserRole.Pharmacist, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Email == email, ct);

    public async Task AddUserAsync(User user, CancellationToken ct = default) => await db.Users.AddAsync(user, ct);

    public void RemoveUser(User user) => db.Users.Remove(user);

    public Task<Stock?> GetStockAsync(int pharmacyId, int productId, CancellationToken ct = default) =>
        db.Stocks
            .Include(s => s.Product).ThenInclude(p => p!.Manufacturer)
            .FirstOrDefaultAsync(s => s.PharmacyId == pharmacyId && s.ProductId == productId, ct);

    public Task<bool> ProductExistsAsync(int productId, CancellationToken ct = default) =>
        db.Products.AnyAsync(p => p.Id == productId, ct);

    public async Task AddStockAsync(Stock stock, CancellationToken ct = default) => await db.Stocks.AddAsync(stock, ct);
}
