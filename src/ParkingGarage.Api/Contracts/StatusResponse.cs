namespace ParkingGarage.Api.Contracts;

/// <summary>
/// Occupancy of the garage.
/// </summary>
public sealed class StatusResponse
{
    /// <summary>Total number of parking spaces.</summary>
    /// <example>50</example>
    public int Capacity { get; init; }

    /// <summary>Number of spaces in use.</summary>
    /// <example>2</example>
    public int OccupiedSpaces { get; init; }

    /// <summary>Number of spaces that are still free.</summary>
    /// <example>48</example>
    public int FreeSpaces { get; init; }

    /// <summary>Cars that are inside now, in order of arrival.</summary>
    public IReadOnlyList<CarInsideResponse> Cars { get; init; } = [];
}
