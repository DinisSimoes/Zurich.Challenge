namespace Zurich.Challenge.Application.UseCases.CreateInsurance
{
    public sealed record CreateInsuranceCommand(
        string Brand,
        string Model,
        decimal VehicleValue,
        string InsuredCpf
    );
}
