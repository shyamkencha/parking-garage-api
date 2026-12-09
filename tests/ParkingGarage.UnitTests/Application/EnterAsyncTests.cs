using Moq;
using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.UnitTests.Application;

public class EnterAsyncTests : ParkingServiceTestBase
{
    [Fact]
    public async Task EnterAsync_NewCar_StoresTheStayAndCommits()
    {
        GivenCarsInside(1);

        var result = await Service.EnterAsync("ab-123 c", CancellationToken.None);

        Assert.Equal("AB123C", result.LicensePlate);
        Assert.Equal(Now, result.EnteredAt);
        Stays.Verify(repository => repository.Add(It.Is<ParkingStay>(stay =>
            stay.LicensePlate == "AB123C" && stay.EnteredAt == Now && stay.IsInside)), Times.Once);
        UnitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        Transaction.Verify(transaction => transaction.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnterAsync_SearchesForTheNormalizedPlate()
    {
        await Service.EnterAsync("ab-123 c", CancellationToken.None);

        Stays.Verify(repository => repository.FindOpenAsync("AB123C", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnterAsync_UsesAnExclusiveTransactionThatIsDisposed()
    {
        await Service.EnterAsync("AB123C", CancellationToken.None);

        UnitOfWork.Verify(unitOfWork => unitOfWork.BeginExclusiveTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        Transaction.Verify(transaction => transaction.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task EnterAsync_LastFreeSpace_IsAllowed()
    {
        GivenCarsInside(Capacity - 1);

        var result = await Service.EnterAsync("AB123C", CancellationToken.None);

        Assert.Equal("AB123C", result.LicensePlate);
        Transaction.Verify(transaction => transaction.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnterAsync_GarageIsFull_ThrowsAndStoresNothing()
    {
        GivenCarsInside(Capacity);

        var exception = await Assert.ThrowsAsync<GarageFullException>(
            () => Service.EnterAsync("AB123C", CancellationToken.None));

        Assert.Equal(Capacity, exception.Capacity);
        Assert.Equal(ErrorCodes.GarageFull, exception.ErrorCode);
        VerifyNothingWasSaved();
        Transaction.Verify(transaction => transaction.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task EnterAsync_CarIsAlreadyInside_ThrowsAndStoresNothing()
    {
        GivenCarIsInside(ParkingStay.Start("AB123C", Now.AddHours(-1)));

        var exception = await Assert.ThrowsAsync<VehicleAlreadyInsideException>(
            () => Service.EnterAsync("ab-123-c", CancellationToken.None));

        Assert.Equal("AB123C", exception.LicensePlate);
        Assert.Equal(ErrorCodes.VehicleAlreadyInside, exception.ErrorCode);
        VerifyNothingWasSaved();
    }

    [Fact]
    public async Task EnterAsync_CarIsAlreadyInsideAndGarageIsFull_ReportsTheDuplicate()
    {
        GivenCarsInside(Capacity);
        GivenCarIsInside(ParkingStay.Start("AB123C", Now.AddHours(-1)));

        await Assert.ThrowsAsync<VehicleAlreadyInsideException>(
            () => Service.EnterAsync("AB123C", CancellationToken.None));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    [InlineData("AB*123")]
    public async Task EnterAsync_InvalidPlate_ThrowsBeforeUsingTheDatabase(string licensePlate)
    {
        await Assert.ThrowsAsync<InvalidLicensePlateException>(
            () => Service.EnterAsync(licensePlate, CancellationToken.None));

        UnitOfWork.Verify(unitOfWork => unitOfWork.BeginExclusiveTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        VerifyNothingWasSaved();
    }
}
