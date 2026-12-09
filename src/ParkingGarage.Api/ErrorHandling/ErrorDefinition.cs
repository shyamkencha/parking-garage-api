namespace ParkingGarage.Api.ErrorHandling;

/// <summary>
/// One entry of the error catalog.
/// <see cref="DetailedMessage"/> may contain placeholders such as {0} that are filled in when the error occurs.
/// </summary>
public sealed class ErrorDefinition
{
    public string Name { get; init; } = string.Empty;

    public int StatusCode { get; init; }

    public int InternalCode { get; init; }

    public string ShortMessage { get; init; } = string.Empty;

    public string DetailedMessage { get; init; } = string.Empty;
}
