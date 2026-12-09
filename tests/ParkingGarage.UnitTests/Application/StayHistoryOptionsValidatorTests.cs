using ParkingGarage.Application.Configuration;

namespace ParkingGarage.UnitTests.Application;

public class StayHistoryOptionsValidatorTests
{
    private readonly StayHistoryOptionsValidator validator = new();

    [Theory]
    [InlineData(25, 100)]
    [InlineData(1, 1)]
    [InlineData(100, 100)]
    public void Validate_ValidLimits_Succeeds(int defaultPageSize, int maxPageSize)
    {
        var result = validator.Validate(null, new StayHistoryOptions { DefaultPageSize = defaultPageSize, MaxPageSize = maxPageSize });

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(0, 0, "MaxPageSize")]
    [InlineData(25, 0, "MaxPageSize")]
    [InlineData(0, 100, "DefaultPageSize")]
    [InlineData(101, 100, "DefaultPageSize")]
    public void Validate_InvalidLimits_FailsAndNamesTheSetting(int defaultPageSize, int maxPageSize, string setting)
    {
        var result = validator.Validate(null, new StayHistoryOptions { DefaultPageSize = defaultPageSize, MaxPageSize = maxPageSize });

        Assert.True(result.Failed);
        Assert.Contains(setting, result.FailureMessage);
    }

    [Fact]
    public void Validate_MissingSection_Fails()
    {
        var result = validator.Validate(null, new StayHistoryOptions());

        Assert.True(result.Failed);
    }
}
