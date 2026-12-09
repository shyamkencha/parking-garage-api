using Microsoft.Extensions.Configuration;
using ParkingGarage.Api.ErrorHandling;

namespace ParkingGarage.UnitTests.Api;

internal static class ShippedErrorCatalog
{
    public static ErrorCatalogOptions Load() =>
        new ConfigurationBuilder()
            .AddJsonFile("errorCatalog.json", optional: false)
            .Build()
            .GetSection(ErrorCatalogOptions.SectionName)
            .Get<ErrorCatalogOptions>()!;
}
