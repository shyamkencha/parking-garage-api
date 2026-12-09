using Microsoft.Extensions.Options;

namespace ParkingGarage.Web.Client;

public sealed class UiOptions
{
    public const string SectionName = "Ui";

    public int HistoryPageSize { get; init; } = 10;

    public int HealthCheckIntervalSeconds { get; init; } = 10;
}

public sealed class UiOptionsValidator : IValidateOptions<UiOptions>
{
    public ValidateOptionsResult Validate(string? name, UiOptions options)
    {
        var failures = new List<string>();

        if (options.HistoryPageSize is < 1 or > 100)
        {
            failures.Add($"{UiOptions.SectionName}:{nameof(options.HistoryPageSize)} must be between 1 and 100.");
        }

        if (options.HealthCheckIntervalSeconds is < 1 or > 300)
        {
            failures.Add($"{UiOptions.SectionName}:{nameof(options.HealthCheckIntervalSeconds)} must be between 1 and 300.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
