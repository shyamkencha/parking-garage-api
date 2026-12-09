namespace ParkingGarage.Domain.Exceptions;

public sealed class InvalidLicensePlateException(string message) : Exception(message);
