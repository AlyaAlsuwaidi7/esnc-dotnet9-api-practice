using FalconCourier.Api.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
namespace FalconCourier.Tests
{//CHECK HOW TO TEST IF THIS WORKS
    public class DeliveryChargeCalculatorTests
    {
        [Fact]
        public void CalculateCharge_ShortTrip_ReturnsBaseCharge()
        {
            decimal result = DeliveryChargeCalculator.CalculateCharge(3);
            Assert.Equal(10.00m, result);
        }
        [Fact]
        public void CalculateCharge_5Distance_ReturnsBaseCharge()
        {
            decimal result = DeliveryChargeCalculator.CalculateCharge(5);
            Assert.Equal(10.00m, result);
        }//for assert equal (), the 10 is the expected, the result is the actual result and they both should match
        [Fact]
        public void CalculateCharge_8Distance_Returns16()
        {
            decimal result = DeliveryChargeCalculator.CalculateCharge(8);
            Assert.Equal(16.00m, result);
        }
        [Fact]
        public void CalculateCharge_30Distance_Returns60()
        {
            decimal result = DeliveryChargeCalculator.CalculateCharge(30);
            Assert.Equal(60.00m, result);
        }
        [Theory]
        [InlineData(6, 12)]
        [InlineData(12, 24)]
        [InlineData(45, 60)]
        public void CalculateCharge_SeveralDistance_ReturnsResult(int distance, decimal charge)//Review
        {
            decimal result = DeliveryChargeCalculator.CalculateCharge(distance);
            Assert.Equal(charge, result);
        }
        [Fact]
        public void CalculateCharge_NegativeDistance_ReturnsError()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => DeliveryChargeCalculator.CalculateCharge(-1));//Review
        }
    }
}
