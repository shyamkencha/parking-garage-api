namespace ParkingGarage.IntegrationTests.Infrastructure;

/// <summary>
/// All integration tests share one fixture and run one after the other.
/// </summary>
[CollectionDefinition(Name)]
public sealed class ParkingApiCollection : ICollectionFixture<ParkingApiFixture>
{
    public const string Name = "Parking API";
}
