using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Application.DTOs
{
    public sealed record PremiumBreakdownDto(
        decimal RiskRate,
        decimal RiskPremium,
        decimal PurePremium,
        decimal CommercialPremium
    );
}
