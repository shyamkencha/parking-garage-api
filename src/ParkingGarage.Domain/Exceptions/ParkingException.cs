namespace ParkingGarage.Domain.Exceptions;

public abstract class ParkingException(int errorCode, string message, params object[] messageArgs) : Exception(message)
{
    public int ErrorCode { get; } = errorCode;

    public object[] MessageArgs { get; } = messageArgs;
}
