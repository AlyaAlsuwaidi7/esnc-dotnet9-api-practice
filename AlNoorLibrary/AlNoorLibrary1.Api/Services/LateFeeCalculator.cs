namespace AlNoorLibrary1.Api.Services
{
    public class LateFeeCalculator
    {
        public static decimal CalculateFee(int daysLate)
        {
            if (daysLate < 0)
                throw new ArgumentOutOfRangeException("Days late cannot be negative.");
            decimal fee = daysLate * 2; //No need to do if dayslate is 0, cause in calculation anything * 0 is 0
            if (daysLate >= 25)
                return 50;
            return fee;
        }
    }
}
