using ParkingGarage.Domain;

namespace ParkingGarage.Application.Abstractions;

/// <summary>
/// Access to the parking stays. Implemented by the infrastructure layer.
/// </summary>
public interface IParkingStayRepository
{
    /// <summary>Finds the stay of a car that is inside the garage, or null when the car is not inside.</summary>
    Task<ParkingStay?> FindOpenAsync(string licensePlate, CancellationToken cancellationToken);

    /// <summary>Number of cars that are inside the garage.</summary>
    Task<int> CountOpenAsync(CancellationToken cancellationToken);

    /// <summary>The stays of all cars that are inside the garage, in order of arrival.</summary>
    Task<IReadOnlyList<ParkingStay>> ListOpenAsync(CancellationToken cancellationToken);

    void Add(ParkingStay stay);
}
