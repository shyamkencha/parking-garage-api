namespace ParkingGarage.Application.Parking;

public sealed record ExitResult(
    string LicensePlate,
    DateTimeOffset EnteredAt,
    DateTimeOffset LeftAt,
    TimeSpan ParkingTime,
    decimal Fee,
    string Currency);
