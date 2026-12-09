using Microsoft.Extensions.Diagnostics.HealthChecks;
using ParkingGarage.Infrastructure.Persistence;

namespace ParkingGarage.Api.Health;

internal sealed class DatabaseHealthCheck(ParkingDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var reachable = await db.Database.CanConnectAsync(cancellationToken);

        return reachable
            ? HealthCheckResult.Healthy("The database answers.")
            : HealthCheckResult.Unhealthy("The database does not answer.");
    }
}
