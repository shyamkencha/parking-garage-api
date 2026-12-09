namespace ParkingGarage.Application.Abstractions;

public interface IUnitOfWork
{
    Task<IUnitOfWorkTransaction> BeginExclusiveTransactionAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
}
