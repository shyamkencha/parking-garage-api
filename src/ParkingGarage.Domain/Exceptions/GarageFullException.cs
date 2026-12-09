namespace ParkingGarage.Domain.Exceptions;

public sealed class GarageFullException(int capacity)
    : Exception($"The garage is full: all {capacity} spaces are occupied.")
{
    public int Capacity { get; } = capacity;
}
