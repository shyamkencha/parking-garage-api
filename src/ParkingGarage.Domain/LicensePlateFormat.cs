using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Domain;

public static class LicensePlateFormat
{
    public const int MinLength = 2;
    public const int MaxLength = 12;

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

    public static string ToSearchText(string? text) =>
        string.IsNullOrWhiteSpace(text)
            ? string.Empty
            : new string(text.Where(c => c is not (' ' or '-')).ToArray()).ToUpperInvariant();
}
