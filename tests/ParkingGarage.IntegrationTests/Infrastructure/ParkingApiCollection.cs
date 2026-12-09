namespace ParkingGarage.IntegrationTests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class ParkingApiCollection : ICollectionFixture<ParkingApiFixture>
{
    public const string Name = "Parking API";
}
