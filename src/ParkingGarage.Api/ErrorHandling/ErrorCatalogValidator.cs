using System.Reflection;
using Microsoft.Extensions.Options;
using ParkingGarage.Domain;

namespace ParkingGarage.Api.ErrorHandling;

/// <summary>
/// Stops the application at startup when the error catalog is incomplete or inconsistent.
/// Every code in <see cref="ErrorCodes"/> must have exactly one entry.
/// </summary>
public sealed class ErrorCatalogValidator : IValidateOptions<ErrorCatalogOptions>
{
    private static readonly int[] RequiredCodes = typeof(ErrorCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.IsLiteral)
        .Select(field => (int)field.GetRawConstantValue()!)
        .ToArray();

    public ValidateOptionsResult Validate(string? name, ErrorCatalogOptions options)
    {
        var failures = new List<string>();
        var definitions = options.GetAll().ToList();

        foreach (var duplicate in definitions.GroupBy(d => d.InternalCode).Where(g => g.Count() > 1))
        {
            failures.Add($"Error code {duplicate.Key} is defined more than once.");
        }

        foreach (var missing in RequiredCodes.Except(definitions.Select(d => d.InternalCode)))
        {
            failures.Add($"Error code {missing} is used by the application but is missing from the error catalog.");
        }

        foreach (var definition in definitions)
        {
            if (string.IsNullOrWhiteSpace(definition.Name)
                || string.IsNullOrWhiteSpace(definition.ShortMessage)
                || string.IsNullOrWhiteSpace(definition.DetailedMessage))
            {
                failures.Add($"Error code {definition.InternalCode} needs a name, a short message and a detailed message.");
            }

            if (definition.StatusCode is < 400 or > 599)
            {
                failures.Add($"Error code {definition.InternalCode} has status code {definition.StatusCode}. It must be between 400 and 599.");
            }
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
