namespace ParkingGarage.Domain;

/// <summary>
/// One visit of a car to the garage. The car is inside for as long as <see cref="LeftAt"/> is empty.
/// </summary>
public sealed class ParkingStay
{
    private ParkingStay()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Normalized license plate, see <see cref="LicensePlateFormat"/>.</summary>
    public string LicensePlate { get; private set; } = string.Empty;

    /// <summary>Moment the car entered, in UTC.</summary>
    public DateTimeOffset EnteredAt { get; private set; }

    /// <summary>Moment the car left, in UTC. Empty while the car is inside.</summary>
    public DateTimeOffset? LeftAt { get; private set; }

    /// <summary>Fee that was charged when the car left. Empty while the car is inside.</summary>
    public decimal? Fee { get; private set; }

    public bool IsInside => LeftAt is null;

    public static ParkingStay Start(string licensePlate, DateTimeOffset enteredAt) => new()
    {
        Id = Guid.CreateVersion7(),
        LicensePlate = licensePlate,
        EnteredAt = enteredAt.ToUniversalTime(),
    };

    public void Finish(DateTimeOffset leftAt, decimal fee)
    {
        if (!IsInside)
        {
            throw new InvalidOperationException("This stay has already finished.");
        }

        var leftAtUtc = leftAt.ToUniversalTime();
        if (leftAtUtc < EnteredAt)
        {
            throw new ArgumentOutOfRangeException(nameof(leftAt), leftAt, "A car cannot leave before it entered.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(fee);

        LeftAt = leftAtUtc;
        Fee = fee;
    }
}
