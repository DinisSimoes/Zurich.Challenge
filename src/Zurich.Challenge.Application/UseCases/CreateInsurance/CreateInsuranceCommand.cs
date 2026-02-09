namespace Zurich.Challenge.Application.UseCases.CreateInsurance
{
    public sealed record CreateInsuranceCommand(
        string Brand,
        string Model,
        decimal VehicleValue,
        string InsuredName,
        string InsuredCpf,
        DateTime InsuredBirthDate
    );
}
