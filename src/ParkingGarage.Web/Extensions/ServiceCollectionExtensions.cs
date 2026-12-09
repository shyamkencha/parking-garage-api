using Microsoft.Extensions.Options;
using ParkingGarage.Web.Client;

namespace ParkingGarage.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddParkingApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<ParkingApiOptions>, ParkingApiOptionsValidator>();
        services.AddOptions<ParkingApiOptions>()
            .Bind(configuration.GetSection(ParkingApiOptions.SectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<UiOptions>, UiOptionsValidator>();
        services.AddOptions<UiOptions>()
            .Bind(configuration.GetSection(UiOptions.SectionName))
            .ValidateOnStart();

        services.AddHttpClient<ParkingApiClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<ParkingApiOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }
}
