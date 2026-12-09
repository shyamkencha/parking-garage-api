namespace ParkingGarage.Application.Stays;

public sealed record StaySearchResult(IReadOnlyList<StayHistoryItem> Items, int TotalCount);
