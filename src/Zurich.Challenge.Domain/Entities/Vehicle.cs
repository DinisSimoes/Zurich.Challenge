using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.Common;
using Zurich.Challenge.Domain.ValueObjects;

namespace Zurich.Challenge.Domain.Entities
{
    public class Vehicle : Entity
    {
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public Money DeclaredValue { get; private set; }

        private Vehicle() { } // EF

        public Vehicle(string brand, string model, decimal declaredValue)
        {
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand is required.");

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model is required.");

            Brand = brand;
            Model = model;
            DeclaredValue = new Money(declaredValue);
        }
    }
}
