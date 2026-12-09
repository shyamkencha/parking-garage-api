namespace ParkingGarage.Domain.Exceptions;

public sealed class VehicleAlreadyInsideException(string licensePlate)
    : Exception($"A car with license plate '{licensePlate}' is already inside the garage.")
{
    public string LicensePlate { get; } = licensePlate;
}
