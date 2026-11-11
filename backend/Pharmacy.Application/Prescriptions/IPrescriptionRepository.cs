using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Prescriptions;

public interface IPrescriptionRepository
{
    Task<Prescription?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Prescription>> GetByUserAsync(int userId, CancellationToken ct = default);
    Task AddAsync(Prescription prescription, CancellationToken ct = default);
    Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default);
    void Remove(Prescription prescription);
    Task SaveChangesAsync(CancellationToken ct = default);
}
