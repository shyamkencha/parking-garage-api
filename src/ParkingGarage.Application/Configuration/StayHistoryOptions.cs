namespace ParkingGarage.Application.Configuration;

public sealed class StayHistoryOptions
{
    public const string SectionName = "StayHistory";

    public int DefaultPageSize { get; init; }

    public int MaxPageSize { get; init; }
}
