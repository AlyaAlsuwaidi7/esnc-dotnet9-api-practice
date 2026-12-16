namespace FalconCourier.Api.Services
{
    public class DeliveryChargeCalculator
    {
        public static decimal CalculateCharge(int distance)
        {
            if (distance < 0)
                throw new ArgumentOutOfRangeException("Distance cannot be negative.");
            decimal charge = 10.00m;
            if (distance > 5)
                charge = charge + (distance - 5) * 2.00m;
            if (distance > 30)
                charge = 60.00m;
            return charge;
        }
    }
}
