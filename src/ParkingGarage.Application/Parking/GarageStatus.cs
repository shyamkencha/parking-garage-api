namespace ParkingGarage.Application.Parking;

public sealed record GarageStatus(
    int Capacity,
    int OccupiedSpaces,
    int FreeSpaces,
    IReadOnlyList<CarInside> Cars);
