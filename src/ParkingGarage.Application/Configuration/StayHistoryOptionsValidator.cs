using Microsoft.Extensions.Options;

namespace ParkingGarage.Application.Configuration;

public sealed class StayHistoryOptionsValidator : IValidateOptions<StayHistoryOptions>
{
    public ValidateOptionsResult Validate(string? name, StayHistoryOptions options)
    {
        var failures = new List<string>();

        if (options.MaxPageSize < 1)
        {
            failures.Add($"{StayHistoryOptions.SectionName}:{nameof(options.MaxPageSize)} must be at least 1.");
        }

        if (options.DefaultPageSize < 1 || options.DefaultPageSize > options.MaxPageSize)
        {
            failures.Add($"{StayHistoryOptions.SectionName}:{nameof(options.DefaultPageSize)} must be between 1 and {nameof(options.MaxPageSize)}.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
