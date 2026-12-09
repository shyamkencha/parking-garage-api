using Microsoft.Extensions.Options;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Application.Stays;

public sealed class StayHistoryService(
    IParkingStayQueries queries,
    IOptions<StayHistoryOptions> historyOptions,
    IOptions<GarageOptions> garageOptions) : IStayHistoryService
{
    public async Task<StayHistoryPage> SearchAsync(StayHistoryQuery query, CancellationToken cancellationToken)
    {
        var criteria = CreateCriteria(query);

        var result = await queries.SearchAsync(criteria, cancellationToken);

        return new StayHistoryPage(
            result.Items,
            criteria.Page,
            criteria.PageSize,
            result.TotalCount,
            garageOptions.Value.Currency);
    }

    private StaySearchCriteria CreateCriteria(StayHistoryQuery query)
    {
        var limits = historyOptions.Value;
        var pageSize = query.PageSize ?? limits.DefaultPageSize;

        if (query.Page < 1)
        {
            throw new InvalidStayQueryException("The page must be 1 or higher.");
        }

        if (pageSize < 1 || pageSize > limits.MaxPageSize)
        {
            throw new InvalidStayQueryException($"The page size must be between 1 and {limits.MaxPageSize}.");
        }

        if ((long)(query.Page - 1) * pageSize > int.MaxValue)
        {
            throw new InvalidStayQueryException("The page is too large.");
        }

        if (query.From > query.To)
        {
            throw new InvalidStayQueryException("'from' must not be later than 'to'.");
        }

        if (!Enum.IsDefined(query.Status))
        {
            throw new InvalidStayQueryException("The status must be All, Inside or Left.");
        }

        if (!Enum.IsDefined(query.SortBy))
        {
            throw new InvalidStayQueryException("The sort field must be EnteredAt, LeftAt, Fee or LicensePlate.");
        }

        if (!Enum.IsDefined(query.SortDirection))
        {
            throw new InvalidStayQueryException("The sort direction must be Ascending or Descending.");
        }

        var plateText = LicensePlateFormat.ToSearchText(query.LicensePlate);
        if (plateText.Length > LicensePlateFormat.MaxLength)
        {
            throw new InvalidStayQueryException(
                $"The license plate filter can have at most {LicensePlateFormat.MaxLength} characters.");
        }

        return new StaySearchCriteria(
            query.Page,
            pageSize,
            plateText.Length == 0 ? null : plateText,
            query.Status,
            query.From,
            query.To,
            query.SortBy,
            query.SortDirection);
    }
}
