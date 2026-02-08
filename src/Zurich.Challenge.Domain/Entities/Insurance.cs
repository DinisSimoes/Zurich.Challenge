using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.Common;
using Zurich.Challenge.Domain.Services;
using Zurich.Challenge.Domain.ValueObjects;

namespace Zurich.Challenge.Domain.Entities
{
    public class Insurance : Entity
    {
        public Guid VehicleId { get; private set; }
        public Guid InsuredId { get; private set; }

        public Money VehicleValueAtQuote { get; private set; }

        public decimal RiskRate { get; private set; }
        public Money RiskPremium { get; private set; }
        public Money PurePremium { get; private set; }
        public Money CommercialPremium { get; private set; }

        public DateTime CreatedAt { get; private set; }

        private Insurance() { }

        private Insurance(
            Vehicle vehicle,
            Insured insured,
            InsuranceCalculationResult calculation)
        {
            VehicleId = vehicle.Id;
            InsuredId = insured.Id;

            VehicleValueAtQuote = vehicle.DeclaredValue;

            RiskRate = calculation.RiskRate;
            RiskPremium = calculation.RiskPremium;
            PurePremium = calculation.PurePremium;
            CommercialPremium = calculation.CommercialPremium;

            CreatedAt = DateTime.UtcNow;
        }

        public static Insurance Quote(Vehicle vehicle, Insured insured)
        {
            var calculation =
                InsuranceCalculator.Calculate(vehicle.DeclaredValue);

            return new Insurance(vehicle, insured, calculation);
        }
    }
}
