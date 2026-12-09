using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.Stays;

namespace ParkingGarage.Api.Contracts;

/// <summary>
/// Paging, filters and sorting of the stay history. Every parameter is optional.
/// </summary>
public sealed class StayHistoryRequest
{
    /// <summary>Page number, starting at 1.</summary>
    /// <example>1</example>
    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    /// <summary>Rows per page. The default and the maximum are configuration.</summary>
    /// <example>25</example>
    [FromQuery(Name = "pageSize")]
    public int? PageSize { get; set; }

    /// <summary>Only stays whose plate contains this text. Case, spaces and hyphens are ignored.</summary>
    /// <example>AB1</example>
    [FromQuery(Name = "licensePlate")]
    public string? LicensePlate { get; set; }

    /// <summary>All stays, only cars that are inside, or only cars that have left.</summary>
    /// <example>Left</example>
    [FromQuery(Name = "status")]
    public StayStatus Status { get; set; } = StayStatus.All;

    /// <summary>Only stays that started at or after this moment. Use UTC, for example 2026-12-09T00:00:00Z.</summary>
    /// <example>2026-12-09T00:00:00Z</example>
    [FromQuery(Name = "from")]
    public DateTimeOffset? From { get; set; }

    /// <summary>Only stays that started at or before this moment. Use UTC, for example 2026-12-09T23:59:59Z.</summary>
    /// <example>2026-12-09T23:59:59Z</example>
    [FromQuery(Name = "to")]
    public DateTimeOffset? To { get; set; }

    /// <summary>Field to sort by.</summary>
    /// <example>EnteredAt</example>
    [FromQuery(Name = "sortBy")]
    public StaySortField SortBy { get; set; } = StaySortField.EnteredAt;

    /// <summary>Sort direction. The newest stays come first by default.</summary>
    /// <example>Descending</example>
    [FromQuery(Name = "sortDirection")]
    public SortDirection SortDirection { get; set; } = SortDirection.Descending;
}
