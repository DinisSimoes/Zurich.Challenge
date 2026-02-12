using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Interfaces.Repositories;

namespace Zurich.Challenge.Application.UseCases.ListInsurances
{
    public sealed class ListInsurancesHandler
    {
        private readonly IInsuranceRepository _repository;

        public ListInsurancesHandler(IInsuranceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<InsuranceListItemDto>> Handle(
            ListInsurancesQuery query,
            CancellationToken ct)
        {
            var insurances = await _repository.GetPagedAsync(
                query.Page,
                query.PageSize,
                ct);

            return insurances.Select(i =>
                new InsuranceListItemDto(
                    i.Id,
                    i.VehicleValue,
                    i.RiskRate,
                    i.Premium,
                    i.InsuredCpf,
                    i.CreatedAt
                )).ToList();
        }
    }
}
