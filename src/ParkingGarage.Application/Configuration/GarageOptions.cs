using ParkingGarage.Domain;

namespace ParkingGarage.Application.Configuration;

/// <summary>
/// Settings of the garage, bound from the "Garage" section of the configuration.
/// </summary>
public sealed class GarageOptions
{
    public const string SectionName = "Garage";

    /// <summary>Number of parking spaces.</summary>
    public int Capacity { get; init; }

    /// <summary>ISO 4217 currency code of all amounts, for example EUR.</summary>
    public string Currency { get; init; } = string.Empty;

    public ParkingTariff Tariff { get; init; } = new();
}
