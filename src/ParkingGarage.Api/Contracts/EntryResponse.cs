namespace ParkingGarage.Api.Contracts;

/// <summary>
/// Confirmation that a car has entered the garage.
/// </summary>
public sealed class EntryResponse
{
    /// <summary>Normalized license plate.</summary>
    /// <example>AB123C</example>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Moment the car entered, in UTC.</summary>
    /// <example>2026-12-09T08:15:00Z</example>
    public DateTime EnteredAt { get; init; }
}
