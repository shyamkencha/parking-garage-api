namespace ParkingGarage.Application.Stays;

public sealed record StayHistoryQuery(
    int Page = 1,
    int? PageSize = null,
    string? LicensePlate = null,
    StayStatus Status = StayStatus.All,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    StaySortField SortBy = StaySortField.EnteredAt,
    SortDirection SortDirection = SortDirection.Descending);
