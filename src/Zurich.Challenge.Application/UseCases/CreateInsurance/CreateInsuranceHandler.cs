using Zurich.Challenge.Application.Interfaces.Repositories;
using Zurich.Challenge.Domain.Entities;

namespace Zurich.Challenge.Application.UseCases.CreateInsurance
{
    public sealed class CreateInsuranceHandler
    {
        private readonly IInsuranceRepository _repository;

        public CreateInsuranceHandler(
            IInsuranceRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(
            CreateInsuranceCommand command,
            CancellationToken ct)
        {
            var vehicle = new Vehicle(
                command.Brand,
                command.Model,
                command.VehicleValue);

            var insured = new Insured(
                command.InsuredName,
                command.InsuredCpf,
                command.InsuredBirthDate);

            var insurance = Insurance.Quote(vehicle, insured);

            await _repository.AddAsync(insurance, ct);

            return insurance.Id;
        }
    }
}
