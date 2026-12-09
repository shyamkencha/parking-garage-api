using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Application.Parking;

public interface IParkingService
{
    Task<EntryResult> EnterAsync(string licensePlate, CancellationToken cancellationToken);

    Task<ExitResult> ExitAsync(string licensePlate, CancellationToken cancellationToken);

    Task<GarageStatus> GetStatusAsync(CancellationToken cancellationToken);
}
