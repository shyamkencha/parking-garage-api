using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using ParkingGarage.Api.ErrorHandling;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Domain;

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

    public static IServiceCollection AddErrorHandling(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<ErrorCatalogOptions>, ErrorCatalogValidator>();
        services.AddOptions<ErrorCatalogOptions>()
            .Bind(configuration.GetSection(ErrorCatalogOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IErrorCatalog, ErrorCatalog>();

        // Invalid request bodies get the same error response as every other error.
        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = context =>
            {
                var catalog = context.HttpContext.RequestServices.GetRequiredService<IErrorCatalog>();
                var error = catalog
                    .Create(ErrorCodes.ValidationError, DescribeModelErrors(context.ModelState))
                    .WithTraceId(context.HttpContext);

                return new ObjectResult(error) { StatusCode = error.StatusCode };
            });

        return services;
    }

    private static string DescribeModelErrors(ModelStateDictionary modelState) =>
        string.Join(" ", modelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .SelectMany(entry => entry.Value!.Errors.Select(error =>
            {
                var message = string.IsNullOrWhiteSpace(error.ErrorMessage) ? "The value is not valid." : error.ErrorMessage;
                return string.IsNullOrEmpty(entry.Key) ? message : $"{entry.Key.TrimStart('$', '.')}: {message}";
            })));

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
