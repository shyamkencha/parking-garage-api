using Moq;
using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Application;

public class GetStatusAsyncTests : ParkingServiceTestBase
{
    private void GivenOpenStays(params ParkingStay[] stays)
    {
        IReadOnlyList<ParkingStay> list = stays;
        Stays.Setup(repository => repository.ListOpenAsync(It.IsAny<CancellationToken>())).ReturnsAsync(list);
    }

    [Fact]
    public async Task GetStatusAsync_EmptyGarage_AllSpacesAreFree()
    {
        GivenOpenStays();

        var status = await Service.GetStatusAsync(CancellationToken.None);

        Assert.Equal(Capacity, status.Capacity);
        Assert.Equal(0, status.OccupiedSpaces);
        Assert.Equal(Capacity, status.FreeSpaces);
        Assert.Empty(status.Cars);
    }

    [Fact]
    public async Task GetStatusAsync_ListsTheCarsInTheOrderOfTheRepository()
    {
        GivenOpenStays(
            ParkingStay.Start("AB123C", Now),
            ParkingStay.Start("XY987Z", Now.AddMinutes(5)));

        var status = await Service.GetStatusAsync(CancellationToken.None);

        Assert.Equal(2, status.OccupiedSpaces);
        Assert.Equal(Capacity - 2, status.FreeSpaces);
        Assert.Collection(
            status.Cars,
            car =>
            {
                Assert.Equal("AB123C", car.LicensePlate);
                Assert.Equal(Now, car.EnteredAt);
            },
            car =>
            {
                Assert.Equal("XY987Z", car.LicensePlate);
                Assert.Equal(Now.AddMinutes(5), car.EnteredAt);
            });
    }

    [Fact]
    public async Task GetStatusAsync_MoreCarsThanCapacity_FreeSpacesNeverGoNegative()
    {
        GivenOpenStays(
            ParkingStay.Start("AA111A", Now),
            ParkingStay.Start("BB222B", Now),
            ParkingStay.Start("CC333C", Now),
            ParkingStay.Start("DD444D", Now));

        var status = await Service.GetStatusAsync(CancellationToken.None);

        Assert.Equal(4, status.OccupiedSpaces);
        Assert.Equal(0, status.FreeSpaces);
    }
}
