using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Domain;

public class FeeCalculatorTests
{
    private static readonly ParkingTariff DefaultTariff = new()
    {
        FreeMinutes = 30,
        HourlyRate = 2m,
        DailyCap = 15m,
    };

    private readonly FeeCalculator calculator = new(DefaultTariff);

    private static TimeSpan Minutes(double minutes) => TimeSpan.FromMinutes(minutes);

    private static TimeSpan Hours(double hours) => TimeSpan.FromHours(hours);

    public static TheoryData<TimeSpan, decimal> ExpectedFees => new()
    {
        // Free time
        { TimeSpan.Zero, 0m },
        { Minutes(20), 0m },
        { Minutes(30), 0m },

        // First started hour after the free time
        { Minutes(30) + TimeSpan.FromSeconds(1), 2m },
        { Minutes(31), 2m },
        { Minutes(35), 2m },
        { Minutes(37), 2m },
        { Minutes(45), 2m },
        { Minutes(60), 2m },
        { Minutes(61), 2m },
        { Minutes(90), 2m },

        // Second started hour
        { Minutes(91), 4m },
        { Hours(2) + Minutes(25), 4m },
        { Hours(3) + Minutes(30), 6m },

        // Cap of 15 euro within 24 hours
        { Hours(7) + Minutes(30), 14m },
        { Hours(7) + Minutes(31), 15m },
        { Hours(24), 15m },

        // A new period of 24 hours starts 24 hours after entry
        { Hours(24) + Minutes(1), 17m },
        { Hours(25), 17m },
        { Hours(48), 30m },
        { Hours(48) + Minutes(1), 32m },
        { Hours(72), 45m },
    };

    [Theory]
    [MemberData(nameof(ExpectedFees))]
    public void Calculate_ReturnsTheExpectedFee(TimeSpan parkedTime, decimal expectedFee)
    {
        var fee = calculator.Calculate(parkedTime);

        Assert.Equal(expectedFee, fee);
    }

    public static TheoryData<TimeSpan, decimal> ExpectedFeesWithCustomTariff => new()
    {
        { Minutes(10), 0m },
        { Minutes(11), 1.5m },
        { Minutes(70), 1.5m },
        { Minutes(71), 3m },
        { Minutes(130), 3m },
        { Minutes(131), 4m },
    };

    [Theory]
    [MemberData(nameof(ExpectedFeesWithCustomTariff))]
    public void Calculate_UsesTheConfiguredTariff(TimeSpan parkedTime, decimal expectedFee)
    {
        var customCalculator = new FeeCalculator(new ParkingTariff
        {
            FreeMinutes = 10,
            HourlyRate = 1.5m,
            DailyCap = 4m,
        });

        var fee = customCalculator.Calculate(parkedTime);

        Assert.Equal(expectedFee, fee);
    }

    [Fact]
    public void Calculate_NegativeParkedTime_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.Calculate(TimeSpan.FromMinutes(-1)));
    }
}
