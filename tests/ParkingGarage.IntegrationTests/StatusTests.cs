using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class StatusTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    [Fact]
    public async Task Status_EmptyGarage_AllSpacesAreFree()
    {
        var status = await Api.GetStatusAsync();

        Assert.Equal(ParkingApiFixture.Capacity, status.Capacity);
        Assert.Equal(0, status.OccupiedSpaces);
        Assert.Equal(ParkingApiFixture.Capacity, status.FreeSpaces);
        Assert.Empty(status.Cars);
    }

    [Fact]
    public async Task Status_ListsTheCarsInOrderOfArrival()
    {
        var first = await Api.EnterSuccessfullyAsync("XY987Z");
        Clock.Advance(TimeSpan.FromMinutes(5));
        var second = await Api.EnterSuccessfullyAsync("AB123C");

        var status = await Api.GetStatusAsync();

        Assert.Equal(2, status.OccupiedSpaces);
        Assert.Equal(ParkingApiFixture.Capacity - 2, status.FreeSpaces);
        Assert.Collection(
            status.Cars,
            car =>
            {
                Assert.Equal("XY987Z", car.LicensePlate);
                Assert.Equal(first.EnteredAt, car.EnteredAt);
            },
            car =>
            {
                Assert.Equal("AB123C", car.LicensePlate);
                Assert.Equal(second.EnteredAt, car.EnteredAt);
            });
    }

    [Fact]
    public async Task Status_ReturnsTimesInUtc()
    {
        await Api.EnterSuccessfullyAsync("AB123C");

        var status = await Api.GetStatusAsync();

        Assert.Equal(DateTimeKind.Utc, Assert.Single(status.Cars).EnteredAt.Kind);
    }
}
