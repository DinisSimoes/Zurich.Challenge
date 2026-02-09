using Zurich.Challenge.Domain.Entities;

namespace Zurich.Challenge.Application.Interfaces.Repositories
{
    public interface IInsuranceRepository
    {
        Task AddAsync(Insurance insurance, CancellationToken ct);
        Task<Insurance?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<IReadOnlyList<Insurance>> GetAllAsync(CancellationToken ct);
    }
}
