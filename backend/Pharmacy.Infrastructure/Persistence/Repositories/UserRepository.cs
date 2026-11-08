using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Auth;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class UserRepository(PharmacyDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Users.Include(u => u.CustomerProfile).FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
        db.Users.Include(u => u.CustomerProfile).FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

    public async Task<IReadOnlyList<User>> GetAllAsync(UserRole? role, CancellationToken ct = default)
    {
        var query = db.Users.AsNoTracking().Include(u => u.CustomerProfile).AsQueryable();
        if (role is { } r) query = query.Where(u => u.Role == r);
        return await query.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToListAsync(ct);
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Email == normalizedEmail, ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await db.Users.AddAsync(user, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}
