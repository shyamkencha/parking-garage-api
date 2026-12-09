namespace ParkingGarage.Web.Tests;

public class DisplayTests
{
    [Fact]
    public void Utc_ShowsTheDateAndTimeAndSaysUtc()
    {
        var value = new DateTime(2026, 12, 9, 8, 5, 3, DateTimeKind.Utc);

        Assert.Equal("2026-12-09 08:05:03 UTC", Display.Utc(value));
    }

    [Fact]
    public void Utc_ConvertsLocalTimeToUtc()
    {
        var local = new DateTime(2026, 12, 9, 8, 5, 3, DateTimeKind.Utc).ToLocalTime();

        Assert.Equal("2026-12-09 08:05:03 UTC", Display.Utc(local));
    }

    [Theory]
    [InlineData(0, 0, 0, "00:00:00")]
    [InlineData(2, 25, 30, "02:25:30")]
    [InlineData(26, 5, 0, "26:05:00")]
    [InlineData(120, 0, 1, "120:00:01")]
    public void Duration_ShowsHoursMinutesAndSeconds(int hours, int minutes, int seconds, string expected)
    {
        Assert.Equal(expected, Display.Duration(new TimeSpan(hours, minutes, seconds)));
    }

    [Theory]
    [InlineData(0, "0.00 EUR")]
    [InlineData(4, "4.00 EUR")]
    [InlineData(15.5, "15.50 EUR")]
    [InlineData(1234.567, "1234.57 EUR")]
    public void Money_ShowsTwoDecimalsAndTheCurrency(double amount, string expected)
    {
        Assert.Equal(expected, Display.Money((decimal)amount, "EUR"));
    }
}
