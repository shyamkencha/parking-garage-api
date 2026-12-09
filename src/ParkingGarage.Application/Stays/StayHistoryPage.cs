namespace ParkingGarage.Application.Stays;

public sealed record StayHistoryPage(
    IReadOnlyList<StayHistoryItem> Items,
    int Page,
    int PageSize,
    int TotalCount,
    string Currency)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
