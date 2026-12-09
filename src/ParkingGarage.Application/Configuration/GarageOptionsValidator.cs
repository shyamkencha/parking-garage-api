using Microsoft.Extensions.Options;

namespace ParkingGarage.Application.Configuration;

/// <summary>
/// Stops the application at startup when the garage configuration is missing or invalid.
/// </summary>
public sealed class GarageOptionsValidator : IValidateOptions<GarageOptions>
{
    public ValidateOptionsResult Validate(string? name, GarageOptions options)
    {
        var failures = new List<string>();
        var section = GarageOptions.SectionName;

        if (options.Capacity < 1)
        {
            failures.Add($"{section}:{nameof(options.Capacity)} must be at least 1.");
        }

        if (string.IsNullOrWhiteSpace(options.Currency))
        {
            failures.Add($"{section}:{nameof(options.Currency)} must be set.");
        }

        if (options.Tariff.FreeMinutes < 0)
        {
            failures.Add($"{section}:Tariff:{nameof(options.Tariff.FreeMinutes)} must not be negative.");
        }

        if (options.Tariff.HourlyRate <= 0)
        {
            failures.Add($"{section}:Tariff:{nameof(options.Tariff.HourlyRate)} must be greater than 0.");
        }

        if (options.Tariff.DailyCap <= 0)
        {
            failures.Add($"{section}:Tariff:{nameof(options.Tariff.DailyCap)} must be greater than 0.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
