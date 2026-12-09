namespace ParkingGarage.IntegrationTests.Infrastructure;

/// <summary>
/// Gives every test an empty garage, an API client and the shared clock.
/// </summary>
public abstract class ParkingApiTestBase(ParkingApiFixture fixture) : IAsyncLifetime
{
    protected ParkingApiFixture Fixture => fixture;

    protected Microsoft.Extensions.Time.Testing.FakeTimeProvider Clock => fixture.Clock;

    protected ParkingApiClient Api { get; } = new(fixture.Factory.CreateClient());

    public Task InitializeAsync() => fixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
