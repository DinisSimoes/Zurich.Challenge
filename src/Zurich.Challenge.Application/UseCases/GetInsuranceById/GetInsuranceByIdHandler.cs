using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Interfaces.Repositories;

namespace Zurich.Challenge.Application.UseCases.GetInsuranceById
{
    public sealed class GetInsuranceByIdHandler
    {
        private readonly IInsuranceRepository _repository;

        public GetInsuranceByIdHandler(IInsuranceRepository repository)
        {
            _repository = repository;
        }

        public async Task<InsuranceResponse?> Handle(
            GetInsuranceByIdQuery query,
            CancellationToken ct)
        {
            var insurance = await _repository.GetByIdAsync(query.Id, ct);

            return insurance is null
                ? null
                : InsuranceResponse.FromEntity(insurance);
        }
    }
}
