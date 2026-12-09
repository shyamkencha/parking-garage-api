namespace ParkingGarage.Api.Contracts;

/// <summary>
/// A car that is currently inside the garage.
/// </summary>
public sealed class CarInsideResponse
{
    /// <summary>Normalized license plate.</summary>
    /// <example>AB123C</example>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Moment the car entered, in UTC.</summary>
    /// <example>2026-12-09T08:15:00Z</example>
    public DateTime EnteredAt { get; init; }
}
