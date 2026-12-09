namespace ParkingGarage.Domain.Exceptions;

/// <summary>
/// Base class of all expected errors of the parking rules.
/// </summary>
/// <param name="errorCode">One of <see cref="ErrorCodes"/>.</param>
/// <param name="message">Message for the log. The text for the client comes from the error catalog.</param>
/// <param name="messageArgs">Values for the placeholders of the catalog's detailed message.</param>
public abstract class ParkingException(int errorCode, string message, params object[] messageArgs) : Exception(message)
{
    public int ErrorCode { get; } = errorCode;

    public object[] MessageArgs { get; } = messageArgs;
}
