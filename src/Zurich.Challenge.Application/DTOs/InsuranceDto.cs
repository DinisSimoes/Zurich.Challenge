namespace Zurich.Challenge.Application.DTOs
{
    public sealed record InsuranceDto(
        Guid Id,
        decimal VehicleValue,
        decimal RiskRate,
        decimal Premium,
        InsuredDto Insured
    );
}
