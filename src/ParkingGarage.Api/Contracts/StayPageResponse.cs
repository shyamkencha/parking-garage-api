namespace ParkingGarage.Api.Contracts;

/// <summary>
/// One page of the stay history.
/// </summary>
public sealed class StayPageResponse
{
    /// <summary>The stays on this page.</summary>
    public IReadOnlyList<StayResponse> Items { get; init; } = [];

    /// <summary>Number of this page, starting at 1.</summary>
    /// <example>1</example>
    public int Page { get; init; }

    /// <summary>Rows per page that were used.</summary>
    /// <example>25</example>
    public int PageSize { get; init; }

    /// <summary>Number of stays that match the filters, on all pages.</summary>
    /// <example>132</example>
    public int TotalCount { get; init; }

    /// <summary>Number of pages. Zero when nothing matches.</summary>
    /// <example>6</example>
    public int TotalPages { get; init; }

    /// <summary>Currency of the fees.</summary>
    /// <example>EUR</example>
    public string Currency { get; init; } = string.Empty;
}
