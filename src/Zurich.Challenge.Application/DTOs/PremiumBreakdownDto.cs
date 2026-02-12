namespace Zurich.Challenge.Application.DTOs
{
    public sealed record PremiumBreakdownDto(
        decimal RiskRate,
        decimal RiskPremium,
        decimal PurePremium,
        decimal CommercialPremium
    );
}
