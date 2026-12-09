namespace ParkingGarage.Domain;

public sealed class FeeCalculator(ParkingTariff tariff) : IFeeCalculator
{
    private static readonly TimeSpan BillingPeriod = TimeSpan.FromHours(24);

    public decimal Calculate(TimeSpan parkedTime)
    {
        if (parkedTime < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(parkedTime), parkedTime, "Parked time cannot be negative.");
        }

        var freeTime = TimeSpan.FromMinutes(tariff.FreeMinutes);
        if (parkedTime <= freeTime)
        {
            return 0m;
        }

        var fee = 0m;
        for (var periodStart = TimeSpan.Zero; periodStart < parkedTime; periodStart += BillingPeriod)
        {
            var periodEnd = Earlier(periodStart + BillingPeriod, parkedTime);
            var billableFrom = Later(periodStart, freeTime);
            var billableTime = periodEnd - billableFrom;

            if (billableTime <= TimeSpan.Zero)
            {
                continue;
            }

            fee += Math.Min(tariff.DailyCap, StartedHours(billableTime) * tariff.HourlyRate);
        }

        return fee;
    }

    private static TimeSpan Earlier(TimeSpan a, TimeSpan b) => a < b ? a : b;

    private static TimeSpan Later(TimeSpan a, TimeSpan b) => a > b ? a : b;

    private static long StartedHours(TimeSpan time) =>
        (time.Ticks + TimeSpan.TicksPerHour - 1) / TimeSpan.TicksPerHour;
}
