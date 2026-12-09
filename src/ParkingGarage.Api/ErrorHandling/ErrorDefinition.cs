namespace ParkingGarage.Api.ErrorHandling;

public sealed class ErrorDefinition
{
    public string Name { get; init; } = string.Empty;

    public int StatusCode { get; init; }

    public int InternalCode { get; init; }

    public string ShortMessage { get; init; } = string.Empty;

    public string DetailedMessage { get; init; } = string.Empty;
}
