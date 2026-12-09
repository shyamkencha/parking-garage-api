using ParkingGarage.Api.Contracts;
using ParkingGarage.Application.Parking;

namespace ParkingGarage.Api.Mapping;

/// <summary>
/// Maps application results to the response models of the API. Times are returned in UTC.
/// </summary>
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
