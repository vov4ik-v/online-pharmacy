using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Admin.Network;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;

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
                p.Stocks.Count,
                db.Orders.Count(o => o.Delivery.PharmacyId == p.Id && !Closed.Contains(o.Status))))
            .ToListAsync(ct);

    public Task<PharmacyStore?> GetPharmacyAsync(int id, CancellationToken ct = default) =>
        db.Pharmacies.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddPharmacyAsync(PharmacyStore pharmacy, CancellationToken ct = default) =>
        await db.Pharmacies.AddAsync(pharmacy, ct);

    public void RemovePharmacy(PharmacyStore pharmacy) => db.Pharmacies.Remove(pharmacy);

    public Task<bool> PharmacyInUseAsync(int id, CancellationToken ct = default) =>
        db.Orders.AnyAsync(o => o.Delivery.PharmacyId == id, ct);

    public Task<Stock?> GetStockAsync(int pharmacyId, int productId, CancellationToken ct = default) =>
        db.Stocks
            .Include(s => s.Product).ThenInclude(p => p!.Manufacturer)
            .FirstOrDefaultAsync(s => s.PharmacyId == pharmacyId && s.ProductId == productId, ct);

    public Task<bool> ProductExistsAsync(int productId, CancellationToken ct = default) =>
        db.Products.AnyAsync(p => p.Id == productId, ct);

    public async Task AddStockAsync(Stock stock, CancellationToken ct = default) => await db.Stocks.AddAsync(stock, ct);
}
