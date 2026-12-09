using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Domain;

public class LicensePlateSearchTextTests
{
    [Theory]
    [InlineData("ab", "AB")]
    [InlineData("a-b 1", "AB1")]
    [InlineData("  ab-123 c  ", "AB123C")]
    [InlineData("AB123C", "AB123C")]
    public void ToSearchText_RemovesSpacesAndHyphensAndUpperCases(string text, string expected)
    {
        Assert.Equal(expected, LicensePlateFormat.ToSearchText(text));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("-")]
    public void ToSearchText_NothingToSearchFor_ReturnsEmptyText(string? text)
    {
        Assert.Equal(string.Empty, LicensePlateFormat.ToSearchText(text));
    }

    [Fact]
    public void ToSearchText_AcceptsPartialPlatesThatNormalizeWouldReject()
    {
        Assert.Equal("A", LicensePlateFormat.ToSearchText("a"));
    }
}
