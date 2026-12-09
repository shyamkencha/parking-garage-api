using System.Reflection;
using Microsoft.Extensions.Options;
using ParkingGarage.Api.ErrorHandling;
using ParkingGarage.Application.Configuration;

namespace ParkingGarage.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGarageOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<GarageOptions>, GarageOptionsValidator>();
        services.AddOptions<GarageOptions>()
            .Bind(configuration.GetSection(GarageOptions.SectionName))
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<ParkingExceptionHandler>();

        return services;
    }

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Parking Garage API",
                Version = "v1",
                Description = "Registers cars entering and leaving a parking garage and calculates the parking fee.",
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile), includeControllerXmlComments: true);
        });

        return services;
    }
}
