namespace ParkingGarage.Domain;

public static class ErrorCodes
{
    public const int ValidationError = 1000;
    public const int InternalServerError = 1001;

    public const int InvalidLicensePlate = 2000;
    public const int GarageFull = 2001;
    public const int VehicleAlreadyInside = 2002;
    public const int VehicleNotInside = 2003;
    public const int InvalidStayQuery = 2004;
}
