using ParkingGarage.Application.Stays;

namespace ParkingGarage.Application.Abstractions;

public interface IParkingStayQueries
{
    Task<StaySearchResult> SearchAsync(StaySearchCriteria criteria, CancellationToken cancellationToken);
}
