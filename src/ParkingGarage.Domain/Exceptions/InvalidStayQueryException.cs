namespace ParkingGarage.Domain.Exceptions;

public sealed class InvalidStayQueryException(string message)
    : ParkingException(ErrorCodes.InvalidStayQuery, message, message);
