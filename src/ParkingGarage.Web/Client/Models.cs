namespace ParkingGarage.Web.Client;

public sealed record CarInsideModel(string LicensePlate, DateTime EnteredAt);

public sealed record StatusModel(int Capacity, int OccupiedSpaces, int FreeSpaces, IReadOnlyList<CarInsideModel> Cars);

public sealed record EntryModel(string LicensePlate, DateTime EnteredAt);

public sealed record ExitModel(
    string LicensePlate,
    DateTime EnteredAt,
    DateTime LeftAt,
    TimeSpan ParkingTime,
    decimal Fee,
    string Currency);

public sealed record StayModel(
    Guid Id,
    string LicensePlate,
    DateTime EnteredAt,
    DateTime? LeftAt,
    TimeSpan? ParkingTime,
    decimal? Fee);

public sealed record StayPageModel(
    IReadOnlyList<StayModel> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string Currency);

public sealed record HealthCheckModel(string Name, string Status, string? Description);

public sealed record HealthModel(string Status, IReadOnlyList<HealthCheckModel> Checks)
{
    public const string UnreachableStatus = "Unreachable";

    public bool IsHealthy => Status == "Healthy";

    public bool IsReachable => Status != UnreachableStatus;

    public static HealthModel Unreachable() => new(UnreachableStatus, []);
}

internal sealed record LicensePlateRequest(string LicensePlate);
