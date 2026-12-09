using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Application.Parking;
using ParkingGarage.Application.Stays;
using ParkingGarage.Domain;

namespace ParkingGarage.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IFeeCalculator>(provider =>
            new FeeCalculator(provider.GetRequiredService<IOptions<GarageOptions>>().Value.Tariff));
        services.AddScoped<IParkingService, ParkingService>();
        services.AddScoped<IStayHistoryService, StayHistoryService>();

        return services;
    }
}
