namespace ParkingGarage.Domain.Exceptions;

public sealed class GarageFullException(int capacity)
    : ParkingException(ErrorCodes.GarageFull, $"The garage is full: all {capacity} spaces are occupied.", capacity)
{
    public int Capacity { get; } = capacity;
}
