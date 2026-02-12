namespace Zurich.Challenge.Application.ReadModels
{
    public sealed record InsuranceReportReadModel(
        decimal AverageVehicleValue,
        decimal AveragePremium,
        decimal AverageRiskPremium,
        int TotalInsurances
    );
}
