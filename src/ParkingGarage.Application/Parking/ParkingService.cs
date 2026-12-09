using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Application.Parking;

public sealed class ParkingService(
    IParkingStayRepository stays,
    IUnitOfWork unitOfWork,
    IFeeCalculator feeCalculator,
    TimeProvider timeProvider,
    IOptions<GarageOptions> options,
    ILogger<ParkingService> logger) : IParkingService
{
    private readonly GarageOptions garage = options.Value;

    public async Task<EntryResult> EnterAsync(string licensePlate, CancellationToken cancellationToken)
    {
        var plate = LicensePlateFormat.Normalize(licensePlate);

        await using var transaction = await unitOfWork.BeginExclusiveTransactionAsync(cancellationToken);

        if (await stays.FindOpenAsync(plate, cancellationToken) is not null)
        {
            logger.LogInformation("Entry rejected for {LicensePlate}: already inside", plate);
            throw new VehicleAlreadyInsideException(plate);
        }

        var occupied = await stays.CountOpenAsync(cancellationToken);
        if (occupied >= garage.Capacity)
        {
            logger.LogInformation("Entry rejected for {LicensePlate}: garage is full ({Occupied}/{Capacity})", plate, occupied, garage.Capacity);
            throw new GarageFullException(garage.Capacity);
        }

        var stay = ParkingStay.Start(plate, timeProvider.GetUtcNow());
        stays.Add(stay);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("Car {LicensePlate} entered at {EnteredAt:O}. Occupied spaces: {Occupied}/{Capacity}", plate, stay.EnteredAt, occupied + 1, garage.Capacity);

        return new EntryResult(stay.LicensePlate, stay.EnteredAt);
    }

    public async Task<ExitResult> ExitAsync(string licensePlate, CancellationToken cancellationToken)
    {
        var plate = LicensePlateFormat.Normalize(licensePlate);

        await using var transaction = await unitOfWork.BeginExclusiveTransactionAsync(cancellationToken);

        var stay = await stays.FindOpenAsync(plate, cancellationToken);
        if (stay is null)
        {
            logger.LogInformation("Exit rejected for {LicensePlate}: not inside", plate);
            throw new VehicleNotInsideException(plate);
        }

        // Never let a clock adjustment produce a negative parking time.
        var leftAt = timeProvider.GetUtcNow();
        if (leftAt < stay.EnteredAt)
        {
            leftAt = stay.EnteredAt;
        }

        var parkingTime = leftAt - stay.EnteredAt;
        var fee = feeCalculator.Calculate(parkingTime);

        stay.Finish(leftAt, fee);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("Car {LicensePlate} left after {ParkingTime} and paid {Fee} {Currency}", plate, parkingTime, fee, garage.Currency);

        return new ExitResult(stay.LicensePlate, stay.EnteredAt, leftAt, parkingTime, fee, garage.Currency);
    }

    public async Task<GarageStatus> GetStatusAsync(CancellationToken cancellationToken)
    {
        var open = await stays.ListOpenAsync(cancellationToken);
        var cars = open.Select(stay => new CarInside(stay.LicensePlate, stay.EnteredAt)).ToList();

        return new GarageStatus(
            garage.Capacity,
            cars.Count,
            Math.Max(0, garage.Capacity - cars.Count),
            cars);
    }
}
