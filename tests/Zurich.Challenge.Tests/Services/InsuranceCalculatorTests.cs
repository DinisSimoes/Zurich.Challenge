using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.Services;
using Zurich.Challenge.Domain.ValueObjects;

namespace Insurance.Domain.Tests.Services
{
    public class InsuranceCalculatorTests
    {
        [Fact]
        public void Should_Calculate_Insurance_Correctly_For_10000_Vehicle()
        {
            var vehicleValue = new Money(10000);

            var result =
                InsuranceCalculator.Calculate(vehicleValue);

            Assert.Equal(0.025m, result.RiskRate);
            Assert.Equal(250m, result.RiskPremium.Amount);
            Assert.Equal(257.50m, result.PurePremium.Amount);
            Assert.Equal(270.38m, result.CommercialPremium.Amount);
        }
    }
}
