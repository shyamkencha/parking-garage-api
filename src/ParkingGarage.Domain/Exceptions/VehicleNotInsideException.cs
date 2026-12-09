namespace ParkingGarage.Domain.Exceptions;

public sealed class VehicleNotInsideException(string licensePlate)
    : ParkingException(ErrorCodes.VehicleNotInside, $"No car with license plate '{licensePlate}' is inside the garage.", licensePlate)
{
    public string LicensePlate { get; } = licensePlate;
}
