using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.ValueObjects;

namespace Zurich.Challenge.Domain.Services
{
    public static class InsuranceCalculator
    {
        private static readonly Percentage SafetyMargin = Percentage.FromPercent(3);
        private static readonly Percentage Profit = Percentage.FromPercent(5);

        private const decimal RiskRate = 0.025m; // 2.5%

        public static InsuranceCalculationResult Calculate(Money vehicleValue)
        {
            var riskPremium = vehicleValue * RiskRate;

            var purePremium =
                riskPremium +
                SafetyMargin.Apply(riskPremium);

            var commercialPremium =
                purePremium +
                Profit.Apply(purePremium);

            return new InsuranceCalculationResult(
                RiskRate,
                riskPremium,
                purePremium,
                commercialPremium);
        }
    }
}
