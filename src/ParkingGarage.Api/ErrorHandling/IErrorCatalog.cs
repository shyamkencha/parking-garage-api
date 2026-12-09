using ParkingGarage.Api.Contracts;

namespace ParkingGarage.Api.ErrorHandling;

public interface IErrorCatalog
{
    ErrorResponse Create(int internalCode, params object?[] messageArgs);
}
