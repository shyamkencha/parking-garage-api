using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Domain;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class ExitsTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    private static readonly TimeSpan ParkedFor = new(2, 25, 30);

    [Fact]
    public async Task Exit_CarIsInside_ReturnsTheParkingTimeAndTheFee()
    {
        var entry = await Api.EnterSuccessfullyAsync("AB123C");
        Clock.Advance(ParkedFor);

        var response = await Api.ExitAsync("ab-123-c");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ExitResponse>();
        Assert.NotNull(body);
        Assert.Equal("AB123C", body.LicensePlate);
        Assert.Equal(entry.EnteredAt, body.EnteredAt);
        Assert.Equal(Clock.GetUtcNow().UtcDateTime, body.LeftAt);
        Assert.Equal(ParkedFor, body.ParkingTime);
        Assert.Equal(4m, body.Fee);
        Assert.Equal("EUR", body.Currency);
    }

    [Theory]
    [InlineData(20, 0)]
    [InlineData(30, 0)]
    [InlineData(31, 2)]
    [InlineData(60, 2)]
    [InlineData(61, 2)]
    [InlineData(91, 4)]
    [InlineData(451, 15)]
    [InlineData(1440, 15)]
    [InlineData(1500, 17)]
    public async Task Exit_ChargesTheFeeOfTheTariff(int minutesParked, int expectedFee)
    {
        await Api.EnterSuccessfullyAsync("AB123C");
        Clock.Advance(TimeSpan.FromMinutes(minutesParked));

        var response = await Api.ExitAsync("AB123C");

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ExitResponse>();
        Assert.NotNull(body);
        Assert.Equal(expectedFee, body.Fee);
    }

    [Fact]
    public async Task Exit_CarIsNotInside_Returns404()
    {
        var response = await Api.ExitAsync("AB123C");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.VehicleNotInside, error.InternalCode);
        Assert.Equal("VehicleNotInside", error.Name);
        Assert.Equal(404, error.StatusCode);
        Assert.Contains("AB123C", error.DetailedMessage);
    }

    [Fact]
    public async Task Exit_SecondTime_Returns404()
    {
        await Api.EnterSuccessfullyAsync("AB123C");
        (await Api.ExitAsync("AB123C")).EnsureSuccessStatusCode();

        var response = await Api.ExitAsync("AB123C");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Exit_RemovesTheCarFromTheStatus()
    {
        await Api.EnterSuccessfullyAsync("AB123C");
        await Api.EnterSuccessfullyAsync("XY987Z");

        (await Api.ExitAsync("AB123C")).EnsureSuccessStatusCode();

        var status = await Api.GetStatusAsync();
        var remaining = Assert.Single(status.Cars);
        Assert.Equal("XY987Z", remaining.LicensePlate);
        Assert.Equal(ParkingApiFixture.Capacity - 1, status.FreeSpaces);
    }

    [Fact]
    public async Task Exit_StoresTheFeeAndTheTimesInTheDatabase()
    {
        await Api.EnterSuccessfullyAsync("AB123C");
        Clock.Advance(ParkedFor);
        (await Api.ExitAsync("AB123C")).EnsureSuccessStatusCode();

        var stay = await Fixture.QueryDatabaseAsync(db => db.Stays.AsNoTracking().SingleAsync(s => s.LicensePlate == "AB123C"));

        Assert.False(stay.IsInside);
        Assert.Equal(4.00m, stay.Fee);
        Assert.Equal(TimeSpan.Zero, stay.EnteredAt.Offset);
        Assert.Equal(TimeSpan.Zero, stay.LeftAt!.Value.Offset);
        Assert.Equal(ParkedFor, stay.LeftAt.Value - stay.EnteredAt);
    }
}
