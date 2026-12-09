namespace ParkingGarage.Domain.Exceptions;

public sealed class VehicleNotInsideException(string licensePlate)
    : Exception($"No car with license plate '{licensePlate}' is inside the garage.")
{
    public string LicensePlate { get; } = licensePlate;
}
