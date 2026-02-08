using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Domain.ValueObjects
{
    public readonly struct Percentage
    {
        public decimal Value { get; }

        private Percentage(decimal value)
        {
            if (value < 0 || value > 1)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Percentage must be between 0 and 1.");

            Value = value;
        }

        public static Percentage FromPercent(decimal percent)
            => new(percent / 100m);

        public Money Apply(Money money)
            => new(money.Amount * Value);

        public static implicit operator decimal(Percentage p)
            => p.Value;
    }
}
