using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.UnitTests.Domain;

public class LicensePlateFormatTests
{
    [Theory]
    [InlineData("AB123C", "AB123C")]
    [InlineData("ab-123-c", "AB123C")]
    [InlineData("  ab 123 c  ", "AB123C")]
    [InlineData("1-ABC-23", "1ABC23")]
    [InlineData("AB", "AB")]
    [InlineData("ABCDEFGHIJKL", "ABCDEFGHIJKL")]
    public void Normalize_ValidPlate_ReturnsUpperCaseWithoutSeparators(string input, string expected)
    {
        var result = LicensePlateFormat.Normalize(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("-")]
    [InlineData("A")]
    [InlineData("ABCDEFGHIJKLM")]
    [InlineData("AB*123")]
    [InlineData("AB_123")]
    [InlineData("AB\t123")]
    [InlineData("ÄB123")]
    public void Normalize_InvalidPlate_Throws(string? input)
    {
        var exception = Assert.Throws<InvalidLicensePlateException>(() => LicensePlateFormat.Normalize(input));

        Assert.Equal(ErrorCodes.InvalidLicensePlate, exception.ErrorCode);
    }

    [Fact]
    public void Normalize_DifferentWritingsOfTheSamePlate_GiveTheSameResult()
    {
        Assert.Equal(
            LicensePlateFormat.Normalize("ab-123 c"),
            LicensePlateFormat.Normalize("AB123C"));
    }
}
