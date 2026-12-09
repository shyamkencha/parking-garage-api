namespace ParkingGarage.Domain;

public interface IFeeCalculator
{
    /// <summary>
    /// Calculates the fee for a stay of the given length.
    /// </summary>
    /// <param name="parkedTime">Time between entering and leaving the garage.</param>
    decimal Calculate(TimeSpan parkedTime);
}
