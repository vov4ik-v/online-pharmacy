using Microsoft.EntityFrameworkCore.Storage;
using Pharmacy.Application.Common;

namespace Pharmacy.Infrastructure.Persistence;

public class UnitOfWork(PharmacyDbContext db) : IUnitOfWork
{
    public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default) =>
        new EfTransaction(await db.Database.BeginTransactionAsync(ct));

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);

    private sealed class EfTransaction(IDbContextTransaction transaction) : ITransaction
    {
        private bool _completed;

        public async Task CommitAsync(CancellationToken ct = default)
        {
            await transaction.CommitAsync(ct);
            _completed = true;
        }

        public async Task RollbackAsync(CancellationToken ct = default)
        {
            if (_completed) return;
            await transaction.RollbackAsync(ct);
            _completed = true;
        }

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
