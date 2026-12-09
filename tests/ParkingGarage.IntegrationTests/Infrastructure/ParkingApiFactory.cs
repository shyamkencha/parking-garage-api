using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ParkingGarage.IntegrationTests.Infrastructure;

/// <summary>
/// Starts the real application in memory. The database is a PostgreSQL container
/// and the clock is controlled by the test.
/// </summary>
public sealed class ParkingApiFactory(string connectionString, TimeProvider clock, int capacity)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = connectionString,
                ["Garage:Capacity"] = capacity.ToString(),
                ["Database:MigrateOnStartup"] = "true",
            }));

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton(clock);
        });
    }
}
