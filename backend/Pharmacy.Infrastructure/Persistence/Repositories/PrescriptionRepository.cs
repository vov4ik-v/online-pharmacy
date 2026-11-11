using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Prescriptions;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class PrescriptionRepository(PharmacyDbContext db) : IPrescriptionRepository
{
    public Task<Prescription?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Prescriptions.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Prescription>> GetByUserAsync(int userId, CancellationToken ct = default) =>
        await db.Prescriptions
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Prescription prescription, CancellationToken ct = default) =>
        await db.Prescriptions.AddAsync(prescription, ct);

    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default) =>
        db.Orders.AnyAsync(o => o.PrescriptionId == id, ct);

    public void Remove(Prescription prescription) => db.Prescriptions.Remove(prescription);

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
