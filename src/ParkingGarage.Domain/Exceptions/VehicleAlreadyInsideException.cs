namespace ParkingGarage.Domain.Exceptions;

public sealed class VehicleAlreadyInsideException(string licensePlate)
    : ParkingException(ErrorCodes.VehicleAlreadyInside, $"A car with license plate '{licensePlate}' is already inside the garage.", licensePlate)
{
    public string LicensePlate { get; } = licensePlate;
}
