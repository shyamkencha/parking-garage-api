using ParkingGarage.Api.ErrorHandling;
using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Api;

public class ErrorCatalogValidatorTests
{
    private readonly ErrorCatalogValidator validator = new();

    private static ErrorDefinition Definition(int code, int statusCode = 400, string text = "text") => new()
    {
        Name = $"Error{code}",
        StatusCode = statusCode,
        InternalCode = code,
        ShortMessage = text,
        DetailedMessage = text,
    };

    [Fact]
    public void Validate_ShippedCatalog_Succeeds()
    {
        var result = validator.Validate(null, ShippedErrorCatalog.Load());

        Assert.True(result.Succeeded, result.FailureMessage);
    }

    [Theory]
    [InlineData(ErrorCodes.ValidationError)]
    [InlineData(ErrorCodes.InternalServerError)]
    [InlineData(ErrorCodes.InvalidLicensePlate)]
    [InlineData(ErrorCodes.GarageFull)]
    [InlineData(ErrorCodes.VehicleAlreadyInside)]
    [InlineData(ErrorCodes.VehicleNotInside)]
    [InlineData(ErrorCodes.InvalidStayQuery)]
    public void Validate_CodeIsMissing_Fails(int missingCode)
    {
        var options = ShippedErrorCatalog.Load();
        options.GenericErrors.RemoveAll(error => error.InternalCode == missingCode);
        options.BusinessErrors.RemoveAll(error => error.InternalCode == missingCode);

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains(missingCode.ToString(), result.FailureMessage);
    }

    [Fact]
    public void Validate_EmptyCatalog_Fails()
    {
        var result = validator.Validate(null, new ErrorCatalogOptions());

        Assert.True(result.Failed);
    }

    [Fact]
    public void Validate_CodeIsDefinedTwice_Fails()
    {
        var options = ShippedErrorCatalog.Load();
        options.BusinessErrors.Add(Definition(ErrorCodes.GarageFull, 409));

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("more than once", result.FailureMessage);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(399)]
    [InlineData(600)]
    public void Validate_StatusCodeOutsideTheErrorRange_Fails(int statusCode)
    {
        var options = ShippedErrorCatalog.Load();
        options.BusinessErrors.Add(Definition(9000, statusCode));

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("9000", result.FailureMessage);
    }

    [Fact]
    public void Validate_ExtraCodeWithAValidDefinition_Succeeds()
    {
        var options = ShippedErrorCatalog.Load();
        options.BusinessErrors.Add(Definition(9000, 422));

        var result = validator.Validate(null, options);

        Assert.True(result.Succeeded, result.FailureMessage);
    }

    [Fact]
    public void Validate_EntryWithoutMessages_Fails()
    {
        var options = ShippedErrorCatalog.Load();
        options.BusinessErrors.Add(Definition(9000, 409, text: " "));

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("9000", result.FailureMessage);
    }
}
