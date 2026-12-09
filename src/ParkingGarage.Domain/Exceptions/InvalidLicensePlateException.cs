namespace ParkingGarage.Domain.Exceptions;

public sealed class InvalidLicensePlateException(string message)
    : ParkingException(ErrorCodes.InvalidLicensePlate, message, message);
