using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ParkingGarage.Application.Abstractions;

namespace ParkingGarage.Infrastructure.Persistence;

internal sealed class UnitOfWork(ParkingDbContext db) : IUnitOfWork
{
    // PostgreSQL advisory lock that is held until the transaction ends.
    private const long GarageLockKey = 7_301_001;

    public async Task<IUnitOfWorkTransaction> BeginExclusiveTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({GarageLockKey})", cancellationToken);
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }

        return new EfTransaction(transaction);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    private sealed class EfTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken) => transaction.CommitAsync(cancellationToken);

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
