using Microsoft.EntityFrameworkCore;
using Zurich.Challenge.Application.Interfaces.Repositories;
using Zurich.Challenge.Domain.Entities;
using Zurich.Challenge.Infrastructure.Persistence.Context;

namespace Zurich.Challenge.Infrastructure.Persistence.Repositories
{
    public sealed class InsuranceRepository
    : IInsuranceRepository
    {
        private readonly AppDbContext _context;

        public InsuranceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Insurance insurance,
            CancellationToken ct)
        {
            await _context.Insurances.AddAsync(insurance, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<Insurance?> GetByIdAsync(
            Guid id,
            CancellationToken ct)
        {
            return await _context.Insurances
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<IReadOnlyList<Insurance>> GetAllAsync(
            CancellationToken ct)
        {
            return await _context.Insurances
                .AsNoTracking()
                .ToListAsync(ct);
        }
    }
}
