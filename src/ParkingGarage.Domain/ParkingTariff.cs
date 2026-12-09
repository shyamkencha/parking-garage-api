namespace ParkingGarage.Domain;

/// <summary>
/// The pricing rules of the garage. All values come from configuration.
/// </summary>
public sealed class ParkingTariff
{
    /// <summary>Minutes at the start of a stay that are free of charge.</summary>
    public int FreeMinutes { get; init; }

    /// <summary>Price per started hour once the free minutes are used up.</summary>
    public decimal HourlyRate { get; init; }

    /// <summary>Maximum amount charged for each period of 24 hours parked.</summary>
    public decimal DailyCap { get; init; }
}
