using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ParkingGarage.Infrastructure.Persistence;

namespace ParkingGarage.Infrastructure;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies all pending EF Core migrations.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ParkingDbContext>>();
        var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();

        logger.LogInformation("Applying database migrations");
        await db.Database.MigrateAsync(cancellationToken);
    }
}
