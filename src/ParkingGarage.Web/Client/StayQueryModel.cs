using System.Globalization;

namespace ParkingGarage.Web.Client;

public enum StayStatusFilter
{
    All,
    Inside,
    Left,
}

public enum StaySortField
{
    EnteredAt,
    LeftAt,
    Fee,
    LicensePlate,
}

public enum SortDirection
{
    Ascending,
    Descending,
}

public sealed class StayQueryModel
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? LicensePlate { get; set; }

    public StayStatusFilter Status { get; set; } = StayStatusFilter.All;

    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    public StaySortField SortBy { get; set; } = StaySortField.EnteredAt;

    public SortDirection SortDirection { get; set; } = SortDirection.Descending;

    public string ToQueryString()
    {
        var parts = new List<string>
        {
            $"page={Page.ToString(CultureInfo.InvariantCulture)}",
            $"pageSize={PageSize.ToString(CultureInfo.InvariantCulture)}",
            $"status={Status}",
            $"sortBy={SortBy}",
            $"sortDirection={SortDirection}",
        };

        if (!string.IsNullOrWhiteSpace(LicensePlate))
        {
            parts.Add($"licensePlate={Uri.EscapeDataString(LicensePlate.Trim())}");
        }

        if (From is { } from)
        {
            parts.Add($"from={FormatUtc(from.Date)}");
        }

        if (To is { } to)
        {
            parts.Add($"to={FormatUtc(to.Date.AddDays(1).AddTicks(-1))}");
        }

        return "?" + string.Join('&', parts);
    }

    private static string FormatUtc(DateTime value) =>
        Uri.EscapeDataString(DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture));
}
