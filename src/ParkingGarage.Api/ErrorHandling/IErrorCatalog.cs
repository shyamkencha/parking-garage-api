using ParkingGarage.Api.Contracts;

namespace ParkingGarage.Api.ErrorHandling;

public interface IErrorCatalog
{
    /// <summary>
    /// Builds the response for an error code. The arguments fill the placeholders of the detailed message.
    /// An unknown code results in the generic internal server error.
    /// </summary>
    ErrorResponse Create(int internalCode, params object?[] messageArgs);
}
