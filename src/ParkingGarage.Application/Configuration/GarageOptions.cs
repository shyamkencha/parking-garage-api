using ParkingGarage.Domain;

namespace ParkingGarage.Application.Configuration;

public sealed class GarageOptions
{
    public const string SectionName = "Garage";

    public int Capacity { get; init; }

    public string Currency { get; init; } = string.Empty;

    public ParkingTariff Tariff { get; init; } = new();
}
