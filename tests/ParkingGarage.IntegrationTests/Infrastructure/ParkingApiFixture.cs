using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using ParkingGarage.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace ParkingGarage.IntegrationTests.Infrastructure;

/// <summary>
/// One PostgreSQL container and one running application for all integration tests.
/// Docker must be running.
/// </summary>
public sealed class ParkingApiFixture : IAsyncLifetime
{
    public const int Capacity = 3;

    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:17").Build();

    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 9, 8, 0, 0, TimeSpan.Zero));

    public ParkingApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await postgres.StartAsync();
        Factory = new ParkingApiFactory(postgres.GetConnectionString(), Clock, Capacity);
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await postgres.DisposeAsync();
    }

    /// <summary>Removes all stays, so every test starts with an empty garage.</summary>
    public async Task ResetDatabaseAsync()
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();

        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE parking_stays");
    }

    /// <summary>Runs a query against the database the application uses.</summary>
    public async Task<T> QueryDatabaseAsync<T>(Func<ParkingDbContext, Task<T>> query)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();

        return await query(db);
    }
}
