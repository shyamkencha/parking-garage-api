namespace ParkingGarage.Application.Abstractions;

/// <summary>
/// Saves changes and provides the transaction that keeps entries and exits consistent.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Starts a transaction that only one request at a time can hold.
    /// Entries and exits use it so the capacity check and the insert cannot interleave.
    /// The transaction rolls back when it is disposed without a commit.
    /// </summary>
    Task<IUnitOfWorkTransaction> BeginExclusiveTransactionAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
}
