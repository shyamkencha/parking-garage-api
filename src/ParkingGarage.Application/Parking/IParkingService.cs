using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Application.Parking;

public interface IParkingService
{
    /// <exception cref="InvalidLicensePlateException">The license plate is not valid.</exception>
    /// <exception cref="VehicleAlreadyInsideException">A car with this plate is already inside.</exception>
    /// <exception cref="GarageFullException">There is no free space.</exception>
    Task<EntryResult> EnterAsync(string licensePlate, CancellationToken cancellationToken);

    /// <exception cref="InvalidLicensePlateException">The license plate is not valid.</exception>
    /// <exception cref="VehicleNotInsideException">No car with this plate is inside.</exception>
    Task<ExitResult> ExitAsync(string licensePlate, CancellationToken cancellationToken);

    Task<GarageStatus> GetStatusAsync(CancellationToken cancellationToken);
}
