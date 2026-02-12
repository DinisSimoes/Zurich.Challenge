using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Exceptions;
using Zurich.Challenge.Application.Interfaces.Repositories;
using Zurich.Challenge.Application.Interfaces.Services;

namespace Zurich.Challenge.Application.UseCases.GetInsuranceById
{
    public sealed class GetInsuranceByIdHandler
    {
        private readonly IInsuranceRepository _repository;
        private readonly IInsuredExternalService _insuredService;

        public GetInsuranceByIdHandler(IInsuranceRepository repository,
            IInsuredExternalService insuredService)
        {
            _repository = repository;
            _insuredService = insuredService;
        }

        public async Task<InsuranceDto?> Handle(
            GetInsuranceByIdQuery query,
            CancellationToken ct)
        {
            var insurance = await _repository.GetByIdAsync(query.Id, ct);
            if (insurance is null)
                return null;

            var insured = await _insuredService
                .GetByCpfAsync(insurance.InsuredCpf, ct);

            if (insured is null)
                throw new InsuredNotFoundException(insurance.InsuredCpf);

            return new InsuranceDto(
                insurance.Id,
                insurance.VehicleValueAtQuote.Amount,
                insurance.RiskRate,
                insurance.CommercialPremium.Amount,
                insured
            );
        }
    }
}
