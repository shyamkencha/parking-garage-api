namespace ParkingGarage.Api.ErrorHandling;

/// <summary>
/// The error catalog, bound from the "ErrorCatalog" section of errorCatalog.json.
/// </summary>
public sealed class ErrorCatalogOptions
{
    public const string SectionName = "ErrorCatalog";

    public List<ErrorDefinition> GenericErrors { get; init; } = [];

    public List<ErrorDefinition> BusinessErrors { get; init; } = [];

    public IEnumerable<ErrorDefinition> GetAll() => GenericErrors.Concat(BusinessErrors);
}
