using Microsoft.Extensions.Options;

namespace ParkingGarage.Web.Client;

public sealed class ParkingApiOptions
{
    public const string SectionName = "ParkingApi";

    public string BaseUrl { get; init; } = string.Empty;

    public int TimeoutSeconds { get; init; } = 10;
}

public sealed class ParkingApiOptionsValidator : IValidateOptions<ParkingApiOptions>
{
    public ValidateOptionsResult Validate(string? name, ParkingApiOptions options)
    {
        var failures = new List<string>();

        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https"))
        {
            failures.Add($"{ParkingApiOptions.SectionName}:{nameof(options.BaseUrl)} must be an absolute http or https address.");
        }

        if (options.TimeoutSeconds is < 1 or > 300)
        {
            failures.Add($"{ParkingApiOptions.SectionName}:{nameof(options.TimeoutSeconds)} must be between 1 and 300.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
