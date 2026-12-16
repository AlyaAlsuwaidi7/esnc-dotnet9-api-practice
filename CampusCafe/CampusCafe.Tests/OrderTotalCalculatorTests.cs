using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CampusCafe.Api.Services;
using Xunit;

namespace CampusCafe.Tests
{
    public class OrderTotalCalculatorTests
    {
        [Fact]
        public void CalculateTotal_NoDIscount_Return24()
        {
            decimal result = OrderTotalCalculator.CalculateTotal(24.00m, 0);
            Assert.Equal(24.00m, result);
        }
        [Fact]
        public void CalculateTotal_FivePercentDiscount_Return22Point80()
        {
            decimal result = OrderTotalCalculator.CalculateTotal(24.00m, 5);
            Assert.Equal(22.80m, result);
        }
        [Fact]
        public void CalculateTotal_RoundDiscountUp_Return11Point87()
        {
            decimal result = OrderTotalCalculator.CalculateTotal(12.00m, 5);
            Assert.Equal(11.87m, result);
        }
        [Fact]
        public void CalculateTotal_ZeroSubtotal_ReturnZero()
        {
            decimal result = OrderTotalCalculator.CalculateTotal(0.00m, 5);
            Assert.Equal(0.00m, result);
        }
        [Theory]
        [InlineData(10.00, 0, 10.00)]
        [InlineData(10.00, 5, 9.50)]
        [InlineData(33.00, 10, 29.70)]
        public void CalculateTotal_DifferentValues_ReturnTotal(decimal subtotal, decimal discountPercent, decimal expected)
        {
            decimal result = OrderTotalCalculator.CalculateTotal(subtotal, discountPercent);
            Assert.Equal(expected, result);
        }
        [Fact]
        public void CalculateTotal_DiscountAbove100_ThrowError()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => OrderTotalCalculator.CalculateTotal(24.00m, 101));
        }
    }
}
