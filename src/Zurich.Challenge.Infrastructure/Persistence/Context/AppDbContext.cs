using Microsoft.EntityFrameworkCore;
using Zurich.Challenge.Domain.Entities;

namespace Zurich.Challenge.Infrastructure.Persistence.Context
{
    public sealed class AppDbContext : DbContext
    {
        public DbSet<Insurance> Insurances => Set<Insurance>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);

            base.OnModelCreating(builder);
        }
    }
}
