using Microsoft.Extensions.Options;
using ParkingGarage.Api.ErrorHandling;
using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Api;

public class ErrorCatalogTests
{
    private static ErrorCatalog ShippedCatalog() => new(Options.Create(ShippedErrorCatalog.Load()));

    private static ErrorCatalog CatalogWith(string detailedMessage) => new(Options.Create(new ErrorCatalogOptions
    {
        GenericErrors =
        [
            new ErrorDefinition
            {
                Name = "InternalServerError",
                StatusCode = 500,
                InternalCode = ErrorCodes.InternalServerError,
                ShortMessage = "Internal server error",
                DetailedMessage = "Something went wrong.",
            },
        ],
        BusinessErrors =
        [
            new ErrorDefinition
            {
                Name = "Example",
                StatusCode = 409,
                InternalCode = 9000,
                ShortMessage = "Example",
                DetailedMessage = detailedMessage,
            },
        ],
    }));

    [Theory]
    [InlineData(ErrorCodes.ValidationError, 400, "ValidationError")]
    [InlineData(ErrorCodes.InternalServerError, 500, "InternalServerError")]
    [InlineData(ErrorCodes.InvalidLicensePlate, 400, "InvalidLicensePlate")]
    [InlineData(ErrorCodes.GarageFull, 409, "GarageFull")]
    [InlineData(ErrorCodes.VehicleAlreadyInside, 409, "VehicleAlreadyInside")]
    [InlineData(ErrorCodes.VehicleNotInside, 404, "VehicleNotInside")]
    [InlineData(ErrorCodes.InvalidStayQuery, 400, "InvalidStayQuery")]
    public void Create_ShippedCatalog_MapsEveryCodeToItsStatusAndName(int code, int expectedStatus, string expectedName)
    {
        var error = ShippedCatalog().Create(code, "value");

        Assert.Equal(code, error.InternalCode);
        Assert.Equal(expectedStatus, error.StatusCode);
        Assert.Equal(expectedName, error.Name);
        Assert.False(string.IsNullOrWhiteSpace(error.ShortMessage));
        Assert.False(string.IsNullOrWhiteSpace(error.DetailedMessage));
    }

    [Fact]
    public void Create_FillsThePlaceholdersOfTheDetailedMessage()
    {
        var error = ShippedCatalog().Create(ErrorCodes.GarageFull, 50);

        Assert.Contains("50", error.DetailedMessage);
        Assert.DoesNotContain("{0}", error.DetailedMessage);
    }

    [Fact]
    public void Create_UnknownCode_ReturnsTheInternalServerError()
    {
        var error = ShippedCatalog().Create(987654);

        Assert.Equal(ErrorCodes.InternalServerError, error.InternalCode);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public void Create_MoreArgumentsThanPlaceholders_IgnoresTheExtraArguments()
    {
        var error = CatalogWith("Value {0}.").Create(9000, "one", "two");

        Assert.Equal("Value one.", error.DetailedMessage);
    }

    [Fact]
    public void Create_FewerArgumentsThanPlaceholders_ReturnsTheTemplateInsteadOfThrowing()
    {
        var error = CatalogWith("Values {0} and {1}.").Create(9000, "one");

        Assert.Equal("Values {0} and {1}.", error.DetailedMessage);
    }

    [Fact]
    public void Create_DoesNotSetATraceId()
    {
        var error = ShippedCatalog().Create(ErrorCodes.GarageFull, 50);

        Assert.Null(error.TraceId);
    }
}
