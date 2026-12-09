using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Domain;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class EntriesTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    [Fact]
    public async Task Enter_NewCar_Returns201AndTheCarIsInside()
    {
        var response = await Api.EnterAsync("AB-123-C");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<EntryResponse>();
        Assert.NotNull(body);
        Assert.Equal("AB123C", body.LicensePlate);
        Assert.Equal(Clock.GetUtcNow().UtcDateTime, body.EnteredAt);

        var status = await Api.GetStatusAsync();
        var car = Assert.Single(status.Cars);
        Assert.Equal("AB123C", car.LicensePlate);
    }

    [Fact]
    public async Task Enter_PlateIsNormalized()
    {
        var entry = await Api.EnterSuccessfullyAsync("  ab 123-c ");

        Assert.Equal("AB123C", entry.LicensePlate);
    }

    [Theory]
    [InlineData("AB123C")]
    [InlineData("ab-123-c")]
    [InlineData(" AB 123 C ")]
    public async Task Enter_SameCarTwice_Returns409(string secondWriting)
    {
        await Api.EnterSuccessfullyAsync("AB123C");

        var response = await Api.EnterAsync(secondWriting);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.VehicleAlreadyInside, error.InternalCode);
        Assert.Equal("VehicleAlreadyInside", error.Name);
        Assert.Contains("AB123C", error.DetailedMessage);
        Assert.False(string.IsNullOrWhiteSpace(error.TraceId));

        var status = await Api.GetStatusAsync();
        Assert.Single(status.Cars);
    }

    [Fact]
    public async Task Enter_WhenTheGarageIsFull_Returns409()
    {
        await FillTheGarageAsync();

        var response = await Api.EnterAsync("ZZ999Z");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.GarageFull, error.InternalCode);
        Assert.Contains(ParkingApiFixture.Capacity.ToString(), error.DetailedMessage);

        var status = await Api.GetStatusAsync();
        Assert.Equal(ParkingApiFixture.Capacity, status.OccupiedSpaces);
        Assert.DoesNotContain(status.Cars, car => car.LicensePlate == "ZZ999Z");
    }

    [Fact]
    public async Task Enter_AfterALeavingCar_TheFreedSpaceCanBeUsed()
    {
        await FillTheGarageAsync();
        (await Api.ExitAsync("CAR01")).EnsureSuccessStatusCode();

        var response = await Api.EnterAsync("ZZ999Z");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Enter_AgainAfterLeaving_IsAllowedAndKeepsBothStays()
    {
        await Api.EnterSuccessfullyAsync("AB123C");
        (await Api.ExitAsync("AB123C")).EnsureSuccessStatusCode();

        var response = await Api.EnterAsync("AB123C");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var stays = await Fixture.QueryDatabaseAsync(db => db.Stays.AsNoTracking().Where(stay => stay.LicensePlate == "AB123C").ToListAsync());
        Assert.Equal(2, stays.Count);
        Assert.Single(stays, stay => stay.IsInside);
    }

    private async Task FillTheGarageAsync()
    {
        for (var number = 1; number <= ParkingApiFixture.Capacity; number++)
        {
            await Api.EnterSuccessfullyAsync($"CAR{number:00}");
        }
    }
}
