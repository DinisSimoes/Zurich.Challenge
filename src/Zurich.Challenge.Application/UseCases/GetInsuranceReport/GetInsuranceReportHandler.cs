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
            var projection = await _repository.GetReportAsync(ct);

            if (projection is null)
            {
                return new InsuranceReportResponse(
                    0, 0, 0, 0);
            }

            return new InsuranceReportResponse(
                projection.AverageVehicleValue,
                projection.AveragePremium,
                projection.AverageRiskPremium,
                projection.TotalInsurances
            );
        }
    }
}
