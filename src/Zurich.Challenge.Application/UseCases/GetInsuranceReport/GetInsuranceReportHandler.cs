using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Interfaces.Repositories;

namespace Zurich.Challenge.Application.UseCases.GetInsuranceReport
{
    public sealed class GetInsuranceReportHandler
    {
        private readonly IInsuranceRepository _repository;

        public GetInsuranceReportHandler(IInsuranceRepository repository)
        {
            _repository = repository;
        }

        public async Task<InsuranceReportResponse> Handle(
            GetInsuranceReportQuery query,
            CancellationToken ct)
        {
            var insurances = await _repository.GetAllAsync(ct);

            if (!insurances.Any())
                return new(0, 0, 0);

            return new InsuranceReportResponse(
                insurances.Average(x => x.VehicleValueAtQuote.Amount),
                insurances.Average(x => x.CommercialPremium.Amount),
                insurances.Count
            );
        }
    }
}
