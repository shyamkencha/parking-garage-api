namespace ParkingGarage.Domain;

public sealed class ParkingStay
{
    private ParkingStay()
    {
    }

    public Guid Id { get; private set; }

    public string LicensePlate { get; private set; } = string.Empty;

    public DateTimeOffset EnteredAt { get; private set; }

    public DateTimeOffset? LeftAt { get; private set; }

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
