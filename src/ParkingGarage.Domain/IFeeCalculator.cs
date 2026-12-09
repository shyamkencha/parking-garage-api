namespace ParkingGarage.Domain;

public interface IFeeCalculator
{
    decimal Calculate(TimeSpan parkedTime);
}
