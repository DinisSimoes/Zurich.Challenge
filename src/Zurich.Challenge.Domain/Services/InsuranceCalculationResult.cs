using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.ValueObjects;

namespace Zurich.Challenge.Domain.Services
{
    public record InsuranceCalculationResult(
    decimal RiskRate,
    Money RiskPremium,
    Money PurePremium,
    Money CommercialPremium);
}
