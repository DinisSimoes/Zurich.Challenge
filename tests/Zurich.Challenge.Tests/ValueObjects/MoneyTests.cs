using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.ValueObjects;

namespace Insurance.Domain.Tests.ValueObjects
{
    public class MoneyTests
    {
        [Fact]
        public void Should_Round_To_Two_Decimals_Using_Bankers_Rounding()
        {
            var money = new Money(10.555m);

            Assert.Equal(10.56m, money);
        }

        [Fact]
        public void Should_Throw_When_Amount_Is_Negative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Money(-1));
        }

        [Fact]
        public void Should_Add_Money_Correctly()
        {
            var result = new Money(10) + new Money(5);

            Assert.Equal(15m, result.Amount);
        }
    }
}
