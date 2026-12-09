using System.Net;
using System.Text.Json;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class HealthTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    [Fact]
    public async Task Live_AnswersWithoutChecks()
    {
        var response = await Api.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Healthy", document.RootElement.GetProperty("status").GetString());
        Assert.Equal(0, document.RootElement.GetProperty("checks").GetArrayLength());
    }

    [Fact]
    public async Task Ready_ChecksTheDatabase()
    {
        var response = await Api.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Healthy", document.RootElement.GetProperty("status").GetString());

        var check = Assert.Single(document.RootElement.GetProperty("checks").EnumerateArray());
        Assert.Equal("database", check.GetProperty("name").GetString());
        Assert.Equal("Healthy", check.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Health_IsNotListedInSwagger()
    {
        var response = await Api.GetAsync("/swagger/v1/swagger.json");

        var json = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("/health", json);
    }
}
