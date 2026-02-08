using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.Entities;

namespace Insurance.Domain.Tests.Entities
{
    public class InsuranceTests
    {
        [Fact]
        public void Should_Create_Insurance_With_Calculated_Values()
        {
            var vehicle =
                new Vehicle("Toyota", "Corolla", 10000);

            var insured =
                new Insured("John Doe", "12345678900",
                    DateTime.UtcNow.AddYears(-30));

            var insurance =
                Insurance.Quote(vehicle, insured);

            Assert.Equal(vehicle.Id, insurance.VehicleId);
            Assert.Equal(insured.Id, insurance.InsuredId);
            Assert.Equal(270.38m,
                insurance.CommercialPremium.Amount);
        }

        [Fact]
        public void Should_Store_Vehicle_Value_At_Quote_Time()
        {
            var vehicle =
                new Vehicle("BMW", "X1", 50000);

            var insured =
                new Insured("Jane", "12345678900",
                    DateTime.UtcNow.AddYears(-25));

            var insurance = Insurance.Quote(vehicle, insured);

            // Simula mudança no valor do veículo
            var updatedVehicle =
                new Vehicle("BMW", "X1", 1000);

            Assert.Equal(50000m,
                insurance.VehicleValueAtQuote.Amount);
        }
    }
}
