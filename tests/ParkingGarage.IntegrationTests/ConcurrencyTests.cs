using System.Net;
using ParkingGarage.Domain;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

/// <summary>
/// Many requests at the same moment must never break the rules.
/// These tests only make sense against a real database.
/// </summary>
[Collection(ParkingApiCollection.Name)]
public sealed class ConcurrencyTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    [Fact]
    public async Task ConcurrentEntries_NeverExceedTheCapacity()
    {
        var plates = Enumerable.Range(1, 12).Select(number => $"CAR{number:00}").ToArray();

        var responses = await Task.WhenAll(plates.Select(plate => Api.EnterAsync(plate)));

        var accepted = responses.Count(response => response.StatusCode == HttpStatusCode.Created);
        var rejected = responses.Where(response => response.StatusCode == HttpStatusCode.Conflict).ToArray();

        Assert.Equal(ParkingApiFixture.Capacity, accepted);
        Assert.Equal(plates.Length - ParkingApiFixture.Capacity, rejected.Length);
        foreach (var response in rejected)
        {
            Assert.Equal(ErrorCodes.GarageFull, (await response.ReadErrorAsync()).InternalCode);
        }

        var status = await Api.GetStatusAsync();
        Assert.Equal(ParkingApiFixture.Capacity, status.OccupiedSpaces);
        Assert.Equal(0, status.FreeSpaces);
    }

    [Fact]
    public async Task ConcurrentEntries_OfTheSameCar_OnlyOneSucceeds()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Api.EnterAsync("AB123C")));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        var rejected = responses.Where(response => response.StatusCode == HttpStatusCode.Conflict).ToArray();
        Assert.Equal(7, rejected.Length);
        foreach (var response in rejected)
        {
            Assert.Equal(ErrorCodes.VehicleAlreadyInside, (await response.ReadErrorAsync()).InternalCode);
        }

        var status = await Api.GetStatusAsync();
        Assert.Single(status.Cars);
    }

    [Fact]
    public async Task ConcurrentExits_OfTheSameCar_OnlyOneSucceeds()
    {
        await Api.EnterSuccessfullyAsync("AB123C");
        Clock.Advance(TimeSpan.FromHours(2));

        var responses = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Api.ExitAsync("AB123C")));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Equal(5, responses.Count(response => response.StatusCode == HttpStatusCode.NotFound));

        var status = await Api.GetStatusAsync();
        Assert.Empty(status.Cars);
    }

    [Fact]
    public async Task ConcurrentEntriesAndExits_KeepTheCountConsistent()
    {
        await Api.EnterSuccessfullyAsync("CAR01");
        await Api.EnterSuccessfullyAsync("CAR02");
        await Api.EnterSuccessfullyAsync("CAR03");

        var exits = new[] { "CAR01", "CAR02", "CAR03" }.Select(plate => Api.ExitAsync(plate));
        var entries = new[] { "NEW01", "NEW02", "NEW03", "NEW04", "NEW05" }.Select(plate => Api.EnterAsync(plate));

        await Task.WhenAll(exits.Concat(entries));

        var status = await Api.GetStatusAsync();
        Assert.InRange(status.OccupiedSpaces, 0, ParkingApiFixture.Capacity);
        Assert.Equal(status.Cars.Count, status.OccupiedSpaces);
        Assert.Equal(ParkingApiFixture.Capacity - status.OccupiedSpaces, status.FreeSpaces);
    }
}
