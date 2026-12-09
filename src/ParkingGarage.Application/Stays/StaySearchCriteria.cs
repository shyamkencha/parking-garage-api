namespace ParkingGarage.Application.Stays;

public sealed record StaySearchCriteria(
    int Page,
    int PageSize,
    string? LicensePlateText,
    StayStatus Status,
    DateTimeOffset? From,
    DateTimeOffset? To,
    StaySortField SortBy,
    SortDirection SortDirection);
