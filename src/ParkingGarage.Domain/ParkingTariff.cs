namespace ParkingGarage.Domain;

public sealed class ParkingTariff
{
    public int FreeMinutes { get; init; }

    public decimal HourlyRate { get; init; }

    public decimal DailyCap { get; init; }
}
