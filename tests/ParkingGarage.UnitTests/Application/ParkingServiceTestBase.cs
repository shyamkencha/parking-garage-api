using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Application.Parking;
using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Application;

/// <summary>
/// Creates a <see cref="ParkingService"/> with mocked ports and a controllable clock.
/// xUnit creates a new instance per test, so every test starts with fresh mocks.
/// </summary>
public abstract class ParkingServiceTestBase
{
    protected const int Capacity = 3;

    protected static readonly DateTimeOffset Now = new(2026, 12, 9, 8, 0, 0, TimeSpan.Zero);

    protected ParkingServiceTestBase()
    {
        UnitOfWork
            .Setup(unitOfWork => unitOfWork.BeginExclusiveTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Transaction.Object);

        Service = new ParkingService(
            Stays.Object,
            UnitOfWork.Object,
            FeeCalculator.Object,
            Clock,
            Microsoft.Extensions.Options.Options.Create(new GarageOptions
            {
                Capacity = Capacity,
                Currency = "EUR",
                Tariff = new ParkingTariff { FreeMinutes = 30, HourlyRate = 2m, DailyCap = 15m },
            }),
            NullLogger<ParkingService>.Instance);
    }

    protected Mock<IParkingStayRepository> Stays { get; } = new();

    protected Mock<IUnitOfWork> UnitOfWork { get; } = new();

    protected Mock<IUnitOfWorkTransaction> Transaction { get; } = new();

    protected Mock<IFeeCalculator> FeeCalculator { get; } = new();

    protected FakeTimeProvider Clock { get; } = new(Now);

    protected ParkingService Service { get; }

    protected void GivenCarsInside(int count) =>
        Stays.Setup(repository => repository.CountOpenAsync(It.IsAny<CancellationToken>())).ReturnsAsync(count);

    protected void GivenCarIsInside(ParkingStay stay) =>
        Stays.Setup(repository => repository.FindOpenAsync(stay.LicensePlate, It.IsAny<CancellationToken>())).ReturnsAsync(stay);

    protected void VerifyNothingWasSaved()
    {
        Stays.Verify(repository => repository.Add(It.IsAny<ParkingStay>()), Times.Never);
        UnitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        Transaction.Verify(transaction => transaction.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
