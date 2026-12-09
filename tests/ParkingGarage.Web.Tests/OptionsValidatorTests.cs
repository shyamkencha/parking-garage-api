using ParkingGarage.Web.Client;

namespace ParkingGarage.Web.Tests;

public class OptionsValidatorTests
{
    [Theory]
    [InlineData("http://localhost:5080", 10)]
    [InlineData("https://parking.example.com/api", 1)]
    [InlineData("http://api:8080", 300)]
    public void ParkingApi_ValidOptions_Succeed(string baseUrl, int timeoutSeconds)
    {
        var result = new ParkingApiOptionsValidator().Validate(null, new ParkingApiOptions { BaseUrl = baseUrl, TimeoutSeconds = timeoutSeconds });

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("", 10, "BaseUrl")]
    [InlineData("localhost:5080", 10, "BaseUrl")]
    [InlineData("/relative", 10, "BaseUrl")]
    [InlineData("ftp://host", 10, "BaseUrl")]
    [InlineData("http://localhost:5080", 0, "TimeoutSeconds")]
    [InlineData("http://localhost:5080", 301, "TimeoutSeconds")]
    public void ParkingApi_InvalidOptions_FailAndNameTheSetting(string baseUrl, int timeoutSeconds, string setting)
    {
        var result = new ParkingApiOptionsValidator().Validate(null, new ParkingApiOptions { BaseUrl = baseUrl, TimeoutSeconds = timeoutSeconds });

        Assert.True(result.Failed);
        Assert.Contains(setting, result.FailureMessage);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void Ui_ValidPageSize_Succeeds(int pageSize)
    {
        Assert.True(new UiOptionsValidator().Validate(null, new UiOptions { HistoryPageSize = pageSize }).Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Ui_InvalidPageSize_Fails(int pageSize)
    {
        var result = new UiOptionsValidator().Validate(null, new UiOptions { HistoryPageSize = pageSize });

        Assert.True(result.Failed);
        Assert.Contains("HistoryPageSize", result.FailureMessage);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(300)]
    public void Ui_ValidHealthCheckInterval_Succeeds(int seconds)
    {
        Assert.True(new UiOptionsValidator().Validate(null, new UiOptions { HealthCheckIntervalSeconds = seconds }).Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(301)]
    public void Ui_InvalidHealthCheckInterval_Fails(int seconds)
    {
        var result = new UiOptionsValidator().Validate(null, new UiOptions { HealthCheckIntervalSeconds = seconds });

        Assert.True(result.Failed);
        Assert.Contains("HealthCheckIntervalSeconds", result.FailureMessage);
    }
}
