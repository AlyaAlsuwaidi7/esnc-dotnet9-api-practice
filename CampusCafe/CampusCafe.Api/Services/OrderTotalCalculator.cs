namespace CampusCafe.Api.Services
{
    public class OrderTotalCalculator
    {
        public static decimal CalculateTotal(decimal subtotal, decimal discountPercent)
        {
            if (subtotal < 0)
                throw new ArgumentOutOfRangeException("Subtotal cannot be negative.");
            if (discountPercent < 0 || discountPercent > 100)
                throw new ArgumentOutOfRangeException("Discount cannot be negative or above 100%.");
            decimal discount = Math.Round(subtotal * (discountPercent/100), 2, MidpointRounding.AwayFromZero);
            decimal total = subtotal - discount;
            return total;
        }
    }
}
