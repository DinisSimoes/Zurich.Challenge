using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Interfaces.Repositories;

namespace Zurich.Challenge.Application.UseCases.GetInsurancePremiumBreakdown
{
    public sealed class GetPremiumBreakdownHandler
    {
        private readonly IInsuranceRepository _repository;

        public GetPremiumBreakdownHandler(IInsuranceRepository repository)
        {
            _repository = repository;
        }

        public async Task<PremiumBreakdownDto?> Handle(
            GetPremiumBreakdownQuery query,
            CancellationToken ct)
        {
            var insurance = await _repository.GetByIdAsync(query.Id, ct);

            if (insurance is null)
                return null;

            return new PremiumBreakdownDto(
                insurance.RiskRate,
                insurance.RiskPremium.Amount,
                insurance.PurePremium.Amount,
                insurance.CommercialPremium.Amount
            );
        }
    }
}
