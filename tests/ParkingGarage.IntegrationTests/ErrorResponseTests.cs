using System.Net;
using ParkingGarage.Domain;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class ErrorResponseTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    [Theory]
    [InlineData("/entries")]
    [InlineData("/exits")]
    public async Task EmptyJsonObject_Returns400WithTheValidationCode(string path)
    {
        var response = await Api.PostJsonAsync(path, "{}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.ValidationError, error.InternalCode);
        Assert.Equal("ValidationError", error.Name);
        Assert.Equal(400, error.StatusCode);
        Assert.Contains("LicensePlate", error.DetailedMessage);
        Assert.False(string.IsNullOrWhiteSpace(error.TraceId));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"licensePlate\": ")]
    [InlineData("{\"licensePlate\": 12345}")]
    public async Task InvalidJson_Returns400WithTheValidationCode(string body)
    {
        var response = await Api.PostJsonAsync("/entries", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.ValidationError, error.InternalCode);
    }

    [Fact]
    public async Task WhitespaceOnlyPlate_Returns400WithTheValidationCode()
    {
        var response = await Api.EnterAsync("   ");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ErrorCodes.ValidationError, (await response.ReadErrorAsync()).InternalCode);
    }

    [Theory]
    [InlineData("A")]
    [InlineData("-")]
    [InlineData("AB*123")]
    [InlineData("ABCDEFGHIJKLM")]
    public async Task InvalidPlate_OnEntry_Returns400WithTheLicensePlateCode(string licensePlate)
    {
        var response = await Api.EnterAsync(licensePlate);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.InvalidLicensePlate, error.InternalCode);
        Assert.Equal("InvalidLicensePlate", error.Name);
    }

    [Fact]
    public async Task InvalidPlate_OnExit_Returns400WithTheLicensePlateCode()
    {
        var response = await Api.ExitAsync("AB*123");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ErrorCodes.InvalidLicensePlate, (await response.ReadErrorAsync()).InternalCode);
    }

    [Fact]
    public async Task Errors_AreReturnedAsJson()
    {
        var response = await Api.ExitAsync("AB123C");

        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }
}
