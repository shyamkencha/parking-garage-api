using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Application.Stays;
using ParkingGarage.Domain;

namespace ParkingGarage.Infrastructure.Persistence;

internal sealed class ParkingStayQueries(ParkingDbContext db) : IParkingStayQueries
{
    public async Task<StaySearchResult> SearchAsync(StaySearchCriteria criteria, CancellationToken cancellationToken)
    {
        var matches = ApplyFilters(db.Stays.AsNoTracking(), criteria);

        var totalCount = await matches.CountAsync(cancellationToken);
        var offset = (criteria.Page - 1) * criteria.PageSize;
        if (offset >= totalCount)
        {
            return new StaySearchResult([], totalCount);
        }

        var items = await ApplySort(matches, criteria)
            .Skip(offset)
            .Take(criteria.PageSize)
            .Select(stay => new StayHistoryItem(stay.Id, stay.LicensePlate, stay.EnteredAt, stay.LeftAt, stay.Fee))
            .ToListAsync(cancellationToken);

        return new StaySearchResult(items, totalCount);
    }

    private static IQueryable<ParkingStay> ApplyFilters(IQueryable<ParkingStay> stays, StaySearchCriteria criteria)
    {
        if (criteria.LicensePlateText is { } text)
        {
            stays = stays.Where(stay => stay.LicensePlate.Contains(text));
        }

        stays = criteria.Status switch
        {
            StayStatus.Inside => stays.Where(stay => stay.LeftAt == null),
            StayStatus.Left => stays.Where(stay => stay.LeftAt != null),
            _ => stays,
        };

        if (criteria.From is { } from)
        {
            var fromUtc = from.ToUniversalTime();
            stays = stays.Where(stay => stay.EnteredAt >= fromUtc);
        }

        if (criteria.To is { } to)
        {
            var toUtc = to.ToUniversalTime();
            stays = stays.Where(stay => stay.EnteredAt <= toUtc);
        }

        return stays;
    }

    private static IOrderedQueryable<ParkingStay> ApplySort(IQueryable<ParkingStay> stays, StaySearchCriteria criteria)
    {
        var descending = criteria.SortDirection == SortDirection.Descending;

        var ordered = criteria.SortBy switch
        {
            StaySortField.LicensePlate => OrderBy(stays, stay => stay.LicensePlate, descending),
            StaySortField.LeftAt => OrderBy(stays, stay => stay.LeftAt, descending),
            StaySortField.Fee => OrderBy(stays, stay => stay.Fee, descending),
            _ => OrderBy(stays, stay => stay.EnteredAt, descending),
        };

        return ordered.ThenBy(stay => stay.Id);
    }

    private static IOrderedQueryable<ParkingStay> OrderBy<TKey>(
        IQueryable<ParkingStay> stays,
        Expression<Func<ParkingStay, TKey>> key,
        bool descending) =>
        descending ? stays.OrderByDescending(key) : stays.OrderBy(key);
}
