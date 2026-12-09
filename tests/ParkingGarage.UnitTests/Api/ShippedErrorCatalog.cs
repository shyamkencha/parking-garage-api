using Microsoft.Extensions.Configuration;
using ParkingGarage.Api.ErrorHandling;

namespace ParkingGarage.UnitTests.Api;

/// <summary>
/// Loads the errorCatalog.json that the API ships with, so the tests check the real file.
/// </summary>
internal static class ShippedErrorCatalog
{
    public static ErrorCatalogOptions Load() =>
        new ConfigurationBuilder()
            .AddJsonFile("errorCatalog.json", optional: false)
            .Build()
            .GetSection(ErrorCatalogOptions.SectionName)
            .Get<ErrorCatalogOptions>()!;
}
