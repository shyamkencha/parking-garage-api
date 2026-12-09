namespace ParkingGarage.Api.Contracts;

/// <summary>
/// Returned for every failed request. Clients should act on <see cref="InternalCode"/>, which never changes.
/// </summary>
public sealed record ErrorResponse
{
    /// <summary>Name of the error.</summary>
    /// <example>GarageFull</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>HTTP status code of the response.</summary>
    /// <example>409</example>
    public int StatusCode { get; init; }

    /// <summary>Stable error code, see the error code list in the documentation.</summary>
    /// <example>2001</example>
    public int InternalCode { get; init; }

    /// <summary>Short description of the error.</summary>
    /// <example>Garage is full</example>
    public string ShortMessage { get; init; } = string.Empty;

    /// <summary>Explanation with the details of this request.</summary>
    /// <example>The garage is full: all 50 spaces are occupied.</example>
    public string DetailedMessage { get; init; } = string.Empty;

    /// <summary>Identifies the request in the logs. Quote it when you report a problem.</summary>
    /// <example>4bf92f3577b34da6a3ce929d0e0e4736</example>
    public string? TraceId { get; init; }
}
