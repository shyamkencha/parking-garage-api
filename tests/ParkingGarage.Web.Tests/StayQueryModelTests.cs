using ParkingGarage.Web.Client;

namespace ParkingGarage.Web.Tests;

public class StayQueryModelTests
{
    [Fact]
    public void ToQueryString_Defaults_AskForTheNewestStaysFirst()
    {
        var query = new StayQueryModel();

        Assert.Equal(
            "?page=1&pageSize=10&status=All&sortBy=EnteredAt&sortDirection=Descending",
            query.ToQueryString());
    }

    [Fact]
    public void ToQueryString_AllValues_UseTheNamesOfTheApi()
    {
        var query = new StayQueryModel
        {
            Page = 3,
            PageSize = 25,
            Status = StayStatusFilter.Left,
            SortBy = StaySortField.Fee,
            SortDirection = SortDirection.Ascending,
        };

        Assert.Equal(
            "?page=3&pageSize=25&status=Left&sortBy=Fee&sortDirection=Ascending",
            query.ToQueryString());
    }

    [Fact]
    public void ToQueryString_PlateText_IsTrimmedAndEscaped()
    {
        var query = new StayQueryModel { LicensePlate = "  a-b 1&x " };

        Assert.Contains("&licensePlate=a-b%201%26x", query.ToQueryString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToQueryString_EmptyPlateText_IsLeftOut(string? licensePlate)
    {
        var query = new StayQueryModel { LicensePlate = licensePlate };

        Assert.DoesNotContain("licensePlate", query.ToQueryString());
    }

    [Fact]
    public void ToQueryString_Dates_CoverTheWholeDaysInUtc()
    {
        var query = new StayQueryModel
        {
            From = new DateTime(2026, 12, 9, 15, 30, 0),
            To = new DateTime(2026, 12, 10, 8, 0, 0),
        };

        var text = query.ToQueryString();

        Assert.Contains("&from=2026-12-09T00%3A00%3A00.0000000Z", text);
        Assert.Contains("&to=2026-12-10T23%3A59%3A59.9999999Z", text);
    }

    [Fact]
    public void ToQueryString_NoDates_LeavesThemOut()
    {
        var text = new StayQueryModel().ToQueryString();

        Assert.DoesNotContain("from=", text);
        Assert.DoesNotContain("to=", text);
    }
}
