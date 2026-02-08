using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Domain.ValueObjects
{
    public readonly struct Money
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount),
                    "Money cannot be negative.");

            Amount = decimal.Round(amount, 2, MidpointRounding.ToEven);
        }

        public static Money Zero => new(0);

        public static Money operator +(Money a, Money b)
            => new(a.Amount + b.Amount);

        public static Money operator *(Money money, decimal multiplier)
            => new(money.Amount * multiplier);

        public static implicit operator decimal(Money m)
            => m.Amount;

        public override string ToString()
            => Amount.ToString("C");
    }
}
