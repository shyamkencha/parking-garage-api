using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Domain;

/// <summary>
/// Validates and normalizes license plates so that "ab-123 c" and "AB123C" identify the same car.
/// </summary>
public static class LicensePlateFormat
{
    public const int MinLength = 2;
    public const int MaxLength = 12;

    /// <summary>
    /// Removes spaces and hyphens and converts the plate to upper case.
    /// </summary>
    /// <exception cref="InvalidLicensePlateException">The plate is empty or contains unsupported characters.</exception>
    public static string Normalize(string? licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            throw new InvalidLicensePlateException("The license plate must not be empty.");
        }

        var normalized = new string(licensePlate.Where(c => c is not (' ' or '-')).ToArray())
            .ToUpperInvariant();

        if (normalized.Length is < MinLength or > MaxLength || !normalized.All(char.IsAsciiLetterOrDigit))
        {
            throw new InvalidLicensePlateException(
                $"The license plate must consist of {MinLength} to {MaxLength} letters or digits. Spaces and hyphens are ignored.");
        }

        return normalized;
    }
}
