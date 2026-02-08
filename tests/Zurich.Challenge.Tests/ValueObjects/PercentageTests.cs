using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.ValueObjects;

namespace Insurance.Domain.Tests.ValueObjects
{
    public class PercentageTests
    {
        [Fact]
        public void Should_Apply_Percentage_Correctly()
        {
            var percentage = Percentage.FromPercent(10);
            var money = new Money(100);

            var result = percentage.Apply(money);

            Assert.Equal(10m, result.Amount);
        }

        [Fact]
        public void Should_Not_Allow_Percentage_Greater_Than_One()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                Percentage.FromPercent(150));
        }
    }
}
