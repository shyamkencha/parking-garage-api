using ParkingGarage.Domain;

namespace ParkingGarage.Application.Abstractions;

public interface IParkingStayRepository
{
    Task<ParkingStay?> FindOpenAsync(string licensePlate, CancellationToken cancellationToken);

    Task<int> CountOpenAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ParkingStay>> ListOpenAsync(CancellationToken cancellationToken);

    void Add(ParkingStay stay);
}
