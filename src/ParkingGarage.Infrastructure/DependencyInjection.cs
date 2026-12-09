using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Infrastructure.Persistence;

namespace ParkingGarage.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, Func<IServiceProvider, string> connectionString)
    {
        services.AddDbContext<ParkingDbContext>((provider, options) => options.UseNpgsql(connectionString(provider)));
        services.AddScoped<IParkingStayRepository, ParkingStayRepository>();
        services.AddScoped<IParkingStayQueries, ParkingStayQueries>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
