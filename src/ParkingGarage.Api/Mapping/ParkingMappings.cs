using ParkingGarage.Api.Contracts;
using ParkingGarage.Application.Parking;
using ParkingGarage.Application.Stays;

namespace ParkingGarage.Api.Mapping;

public static class ParkingMappings
{
    public static EntryResponse ToResponse(this EntryResult result) => new()
    {
        LicensePlate = result.LicensePlate,
        EnteredAt = result.EnteredAt.UtcDateTime,
    };

    public static ExitResponse ToResponse(this ExitResult result) => new()
    {
        LicensePlate = result.LicensePlate,
        EnteredAt = result.EnteredAt.UtcDateTime,
        LeftAt = result.LeftAt.UtcDateTime,
        ParkingTime = result.ParkingTime,
        Fee = result.Fee,
        Currency = result.Currency,
    };

    public static StayPageResponse ToResponse(this StayHistoryPage page) => new()
    {
        Items = page.Items.Select(stay => new StayResponse
        {
            Id = stay.Id,
            LicensePlate = stay.LicensePlate,
            EnteredAt = stay.EnteredAt.UtcDateTime,
            LeftAt = stay.LeftAt?.UtcDateTime,
            ParkingTime = stay.ParkingTime,
            Fee = stay.Fee,
        }).ToList(),
        Page = page.Page,
        PageSize = page.PageSize,
        TotalCount = page.TotalCount,
        TotalPages = page.TotalPages,
        Currency = page.Currency,
    };

    public static StatusResponse ToResponse(this GarageStatus status) => new()
    {
        Capacity = status.Capacity,
        OccupiedSpaces = status.OccupiedSpaces,
        FreeSpaces = status.FreeSpaces,
        Cars = status.Cars.Select(car => new CarInsideResponse
        {
            LicensePlate = car.LicensePlate,
            EnteredAt = car.EnteredAt.UtcDateTime,
        }).ToList(),
    };
}
