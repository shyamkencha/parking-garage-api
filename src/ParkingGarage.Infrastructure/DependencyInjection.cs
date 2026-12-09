using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Infrastructure.Persistence;

namespace ParkingGarage.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ParkingDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IParkingStayRepository, ParkingStayRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
