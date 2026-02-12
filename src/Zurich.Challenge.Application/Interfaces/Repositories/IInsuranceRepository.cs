using Zurich.Challenge.Application.ReadModels;
using Zurich.Challenge.Application.UseCases.GetInsuranceReport;
using Zurich.Challenge.Domain.Entities;

namespace Zurich.Challenge.Application.Interfaces.Repositories
{
    public interface IInsuranceRepository
    {
        Task AddAsync(Insurance insurance, CancellationToken ct);
        Task<Insurance?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<IReadOnlyList<Insurance>> GetAllAsync(CancellationToken ct);

        Task<InsuranceReportReadModel?> GetReportAsync(CancellationToken ct);

        Task<IReadOnlyList<InsuranceListReadModel>> GetPagedAsync(
            int page,
            int pageSize,
            CancellationToken ct);
    }
}
