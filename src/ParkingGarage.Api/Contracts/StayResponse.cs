namespace ParkingGarage.Api.Contracts;

/// <summary>
/// One visit of a car. The exit time, parking time and fee are empty while the car is inside.
/// </summary>
public sealed class StayResponse
{
    /// <summary>Identifier of the stay.</summary>
    /// <example>019b0b6c-7d9e-7a3e-9c52-3f2a8f6d1c11</example>
    public Guid Id { get; init; }

    /// <summary>Normalized license plate.</summary>
    /// <example>AB123C</example>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Moment the car entered, in UTC.</summary>
    /// <example>2026-12-09T08:15:00Z</example>
    public DateTime EnteredAt { get; init; }

    /// <summary>Moment the car left, in UTC.</summary>
    /// <example>2026-12-09T10:40:30Z</example>
    public DateTime? LeftAt { get; init; }

    /// <summary>Time between entering and leaving, formatted as hh:mm:ss.</summary>
    /// <example>02:25:30</example>
    public TimeSpan? ParkingTime { get; init; }

    /// <summary>Fee that was charged when the car left.</summary>
    /// <example>4.00</example>
    public decimal? Fee { get; init; }
}
