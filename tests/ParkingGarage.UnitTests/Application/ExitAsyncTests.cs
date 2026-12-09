using Moq;
using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.UnitTests.Application;

public class ExitAsyncTests : ParkingServiceTestBase
{
    private static readonly TimeSpan ParkedFor = new(2, 25, 30);

    [Fact]
    public async Task ExitAsync_CarIsInside_ChargesTheFeeAndFinishesTheStay()
    {
        var stay = ParkingStay.Start("AB123C", Now);
        GivenCarIsInside(stay);
        FeeCalculator.Setup(calculator => calculator.Calculate(ParkedFor)).Returns(4m);
        Clock.Advance(ParkedFor);

        var result = await Service.ExitAsync("ab-123 c", CancellationToken.None);

        Assert.Equal("AB123C", result.LicensePlate);
        Assert.Equal(Now, result.EnteredAt);
        Assert.Equal(Now + ParkedFor, result.LeftAt);
        Assert.Equal(ParkedFor, result.ParkingTime);
        Assert.Equal(4m, result.Fee);
        Assert.Equal("EUR", result.Currency);

        Assert.False(stay.IsInside);
        Assert.Equal(Now + ParkedFor, stay.LeftAt);
        Assert.Equal(4m, stay.Fee);

        FeeCalculator.Verify(calculator => calculator.Calculate(ParkedFor), Times.Once);
        UnitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        Transaction.Verify(transaction => transaction.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        Transaction.Verify(transaction => transaction.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task ExitAsync_SearchesForTheNormalizedPlate()
    {
        GivenCarIsInside(ParkingStay.Start("AB123C", Now));

        await Service.ExitAsync("ab-123 c", CancellationToken.None);

        Stays.Verify(repository => repository.FindOpenAsync("AB123C", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExitAsync_CarIsNotInside_ThrowsAndChargesNothing()
    {
        var exception = await Assert.ThrowsAsync<VehicleNotInsideException>(
            () => Service.ExitAsync("AB123C", CancellationToken.None));

        Assert.Equal("AB123C", exception.LicensePlate);
        Assert.Equal(ErrorCodes.VehicleNotInside, exception.ErrorCode);
        FeeCalculator.Verify(calculator => calculator.Calculate(It.IsAny<TimeSpan>()), Times.Never);
        VerifyNothingWasSaved();
        Transaction.Verify(transaction => transaction.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task ExitAsync_ClockIsBehindTheEntryTime_ChargesZeroParkingTime()
    {
        var stay = ParkingStay.Start("AB123C", Now.AddMinutes(5));
        GivenCarIsInside(stay);
        FeeCalculator.Setup(calculator => calculator.Calculate(TimeSpan.Zero)).Returns(0m);

        var result = await Service.ExitAsync("AB123C", CancellationToken.None);

        Assert.Equal(TimeSpan.Zero, result.ParkingTime);
        Assert.Equal(stay.EnteredAt, result.LeftAt);
        Assert.Equal(0m, result.Fee);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    [InlineData("AB*123")]
    public async Task ExitAsync_InvalidPlate_ThrowsBeforeUsingTheDatabase(string licensePlate)
    {
        await Assert.ThrowsAsync<InvalidLicensePlateException>(
            () => Service.ExitAsync(licensePlate, CancellationToken.None));

        UnitOfWork.Verify(unitOfWork => unitOfWork.BeginExclusiveTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        VerifyNothingWasSaved();
    }
}
