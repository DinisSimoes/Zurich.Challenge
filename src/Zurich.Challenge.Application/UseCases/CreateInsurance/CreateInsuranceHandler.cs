using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Exceptions;
using Zurich.Challenge.Application.Interfaces.Repositories;
using Zurich.Challenge.Application.Interfaces.Services;
using Zurich.Challenge.Domain.Entities;
using Zurich.Challenge.Domain.Exceptions;

namespace Zurich.Challenge.Application.UseCases.CreateInsurance
{
    public sealed class CreateInsuranceHandler
    {
        private readonly IInsuranceRepository _repository;
        private readonly IInsuredExternalService _insuredService;

        public CreateInsuranceHandler(
            IInsuranceRepository repository,
            IInsuredExternalService insuredService)
        {
            _repository = repository;
            _insuredService = insuredService;
        }

        public async Task<InsuranceResponse> Handle(
            CreateInsuranceCommand command,
            CancellationToken ct)
        {
            var insuredExternal = await _insuredService
                .GetByCpfAsync(command.InsuredCpf, ct);

            if (insuredExternal is null)
                throw new InsuredNotFoundException(command.InsuredCpf);

            var insured = new Insured(
                insuredExternal.Name,
                insuredExternal.Cpf,
                insuredExternal.BirthDate);

            var vehicle = new Vehicle(
                command.Brand,
                command.Model,
                command.VehicleValue);

            var insurance = Insurance.Quote(vehicle, insured);

            await _repository.AddAsync(insurance, ct);

            return InsuranceResponse.FromEntity(insurance);
        }
    }
}
