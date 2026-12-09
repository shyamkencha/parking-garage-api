namespace ParkingGarage.Api.Contracts;

/// <summary>
/// Parking time and fee of a car that left the garage.
/// </summary>
public sealed class ExitResponse
{
    /// <summary>Normalized license plate.</summary>
    /// <example>AB123C</example>
    public string LicensePlate { get; init; } = string.Empty;

    /// <summary>Moment the car entered, in UTC.</summary>
    /// <example>2026-12-09T08:15:00Z</example>
    public DateTime EnteredAt { get; init; }

    /// <summary>Moment the car left, in UTC.</summary>
    /// <example>2026-12-09T10:40:30Z</example>
    public DateTime LeftAt { get; init; }

    /// <summary>Time the car was parked, formatted as [d.]hh:mm:ss.</summary>
    /// <example>02:25:30</example>
    public TimeSpan ParkingTime { get; init; }

    /// <summary>Amount to pay.</summary>
    /// <example>4.00</example>
    public decimal Fee { get; init; }

    /// <summary>Currency of the fee (ISO 4217).</summary>
    /// <example>EUR</example>
    public string Currency { get; init; } = string.Empty;
}
