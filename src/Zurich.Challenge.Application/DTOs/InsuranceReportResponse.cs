namespace Zurich.Challenge.Application.DTOs
{
    public sealed record InsuranceReportResponse(
        decimal AverageVehicleValue,
        decimal AverageCommercialPremium,
        decimal AverageRiskPremium,
        int TotalPolicies
    );
}
