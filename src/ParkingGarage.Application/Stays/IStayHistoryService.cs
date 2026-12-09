namespace ParkingGarage.Application.Stays;

public interface IStayHistoryService
{
    Task<StayHistoryPage> SearchAsync(StayHistoryQuery query, CancellationToken cancellationToken);
}
