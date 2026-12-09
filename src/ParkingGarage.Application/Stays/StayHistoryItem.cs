namespace ParkingGarage.Application.Stays;

public sealed record StayHistoryItem(
    Guid Id,
    string LicensePlate,
    DateTimeOffset EnteredAt,
    DateTimeOffset? LeftAt,
    decimal? Fee)
{
    public TimeSpan? ParkingTime => LeftAt - EnteredAt;
}
