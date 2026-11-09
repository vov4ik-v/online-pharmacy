using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Carts;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class CartRepository(PharmacyDbContext db) : ICartRepository
{
    public Task<Cart?> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Manufacturer)
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Stocks)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public Task<Product?> GetProductAsync(int productId, CancellationToken ct = default) =>
        db.Products
            .Include(p => p.Manufacturer)
            .Include(p => p.Stocks)
            .FirstOrDefaultAsync(p => p.Id == productId, ct);

    public async Task AddAsync(Cart cart, CancellationToken ct = default) =>
        await db.Carts.AddAsync(cart, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}
