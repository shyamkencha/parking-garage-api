using System.Globalization;
using Microsoft.Extensions.Options;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Domain;

namespace ParkingGarage.Api.ErrorHandling;

public sealed class ErrorCatalog(IOptions<ErrorCatalogOptions> options) : IErrorCatalog
{
    private readonly Dictionary<int, ErrorDefinition> definitions =
        options.Value.GetAll().ToDictionary(definition => definition.InternalCode);

    public ErrorResponse Create(int internalCode, params object?[] messageArgs)
    {
        var definition = definitions.GetValueOrDefault(internalCode)
            ?? definitions[ErrorCodes.InternalServerError];

        return new ErrorResponse
        {
            Name = definition.Name,
            StatusCode = definition.StatusCode,
            InternalCode = definition.InternalCode,
            ShortMessage = definition.ShortMessage,
            DetailedMessage = Format(definition.DetailedMessage, messageArgs),
        };
    }

    private static string Format(string template, object?[] args)
    {
        try
        {
            return string.Format(CultureInfo.InvariantCulture, template, args);
        }
        catch (FormatException)
        {
            return template;
        }
    }
}
