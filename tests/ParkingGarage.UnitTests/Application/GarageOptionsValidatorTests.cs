using ParkingGarage.Application.Configuration;
using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Application;

public class GarageOptionsValidatorTests
{
    private readonly GarageOptionsValidator validator = new();

    private static GarageOptions ValidOptions(
        int capacity = 50,
        string currency = "EUR",
        int freeMinutes = 30,
        decimal hourlyRate = 2m,
        decimal dailyCap = 15m) => new()
    {
        Capacity = capacity,
        Currency = currency,
        Tariff = new ParkingTariff { FreeMinutes = freeMinutes, HourlyRate = hourlyRate, DailyCap = dailyCap },
    };

    [Fact]
    public void Validate_ValidOptions_Succeeds()
    {
        var result = validator.Validate(null, ValidOptions());

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_NoFreeMinutes_Succeeds()
    {
        var result = validator.Validate(null, ValidOptions(freeMinutes: 0));

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_EmptyConfiguration_Fails()
    {
        var result = validator.Validate(null, new GarageOptions());

        Assert.True(result.Failed);
    }

    public static TheoryData<GarageOptions, string> InvalidOptions => new()
    {
        { ValidOptions(capacity: 0), "Capacity" },
        { ValidOptions(capacity: -5), "Capacity" },
        { ValidOptions(currency: ""), "Currency" },
        { ValidOptions(currency: "  "), "Currency" },
        { ValidOptions(freeMinutes: -1), "FreeMinutes" },
        { ValidOptions(hourlyRate: 0m), "HourlyRate" },
        { ValidOptions(dailyCap: 0m), "DailyCap" },
    };

    [Theory]
    [MemberData(nameof(InvalidOptions))]
    public void Validate_InvalidOptions_FailsAndNamesTheSetting(GarageOptions options, string setting)
    {
        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains(setting, result.FailureMessage);
    }
}
