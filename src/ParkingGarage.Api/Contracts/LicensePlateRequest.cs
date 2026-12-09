using System.ComponentModel.DataAnnotations;

namespace ParkingGarage.Api.Contracts;

/// <summary>
/// Identifies the car that enters or leaves the garage.
/// </summary>
public sealed class LicensePlateRequest
{
    /// <summary>
    /// License plate of the car. Letters are case-insensitive, spaces and hyphens are ignored.
    /// </summary>
    /// <example>AB-123-C</example>
    [Required]
    [StringLength(32, MinimumLength = 1)]
    public string LicensePlate { get; init; } = string.Empty;
}
