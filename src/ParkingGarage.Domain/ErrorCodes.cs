namespace ParkingGarage.Domain;

/// <summary>
/// Stable numeric codes of the errors the API can return.
/// The texts that belong to a code live in the error catalog (errorCatalog.json).
/// 1xxx are generic errors, 2xxx are parking rules.
/// </summary>
public static class ErrorCodes
{
    public const int ValidationError = 1000;
    public const int InternalServerError = 1001;

    public const int InvalidLicensePlate = 2000;
    public const int GarageFull = 2001;
    public const int VehicleAlreadyInside = 2002;
    public const int VehicleNotInside = 2003;
}
