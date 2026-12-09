using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Application.Parking;
using ParkingGarage.Domain;

namespace ParkingGarage.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the application services. <see cref="GarageOptions"/> must be registered by the host.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IFeeCalculator>(provider =>
            new FeeCalculator(provider.GetRequiredService<IOptions<GarageOptions>>().Value.Tariff));
        services.AddScoped<IParkingService, ParkingService>();

        return services;
    }
}
