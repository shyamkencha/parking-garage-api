using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Domain;

namespace ParkingGarage.Infrastructure.Persistence;

internal sealed class ParkingStayRepository(ParkingDbContext db) : IParkingStayRepository
{
    public Task<ParkingStay?> FindOpenAsync(string licensePlate, CancellationToken cancellationToken) =>
        db.Stays.SingleOrDefaultAsync(stay => stay.LicensePlate == licensePlate && stay.LeftAt == null, cancellationToken);

    public Task<int> CountOpenAsync(CancellationToken cancellationToken) =>
        db.Stays.CountAsync(stay => stay.LeftAt == null, cancellationToken);

    public async Task<IReadOnlyList<ParkingStay>> ListOpenAsync(CancellationToken cancellationToken) =>
        await db.Stays
            .AsNoTracking()
            .Where(stay => stay.LeftAt == null)
            .OrderBy(stay => stay.EnteredAt)
            .ToListAsync(cancellationToken);

    public void Add(ParkingStay stay) => db.Stays.Add(stay);
}
