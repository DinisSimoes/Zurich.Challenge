using Microsoft.EntityFrameworkCore;
using Zurich.Challenge.Application.Interfaces.Repositories;
using Zurich.Challenge.Application.ReadModels;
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

        public async Task<InsuranceReportReadModel?> GetReportAsync(CancellationToken ct)
        {
            return await _context.Insurances
                .Select(x => new
                {
                    VehicleValue = x.VehicleValueAtQuote.Amount,
                    Premium = x.CommercialPremium.Amount,
                    RiskPremium = x.RiskPremium.Amount
                })
                .GroupBy(_ => 1)
                .Select(g => new InsuranceReportReadModel(
                    g.Average(x => x.VehicleValue),
                    g.Average(x => x.Premium),
                    g.Average(x => x.RiskPremium),
                    g.Count()
                ))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<IReadOnlyList<InsuranceListReadModel>> GetPagedAsync(
    int page,
    int pageSize,
    CancellationToken ct)
        {
            return await _context.Insurances
        .AsNoTracking()
        .OrderByDescending(x => x.CreatedAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(x => new InsuranceListReadModel(
            x.Id,
            x.VehicleValueAtQuote.Amount,
            x.RiskRate,
            x.CommercialPremium.Amount,
            x.InsuredCpf,
            x.CreatedAt
        ))
        .ToListAsync(ct);
        }
    }
}
