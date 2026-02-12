using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zurich.Challenge.Domain.Entities;

namespace Zurich.Challenge.Infrastructure.Persistence.Mappings
{
    public sealed class InsuranceMapping
    : IEntityTypeConfiguration<Insurance>
    {
        public void Configure(EntityTypeBuilder<Insurance> builder)
        {
            builder.ToTable("insurances");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.VehicleId)
                .IsRequired();

            builder.Property(x => x.InsuredCpf)
            .HasMaxLength(11)
            .IsRequired();

            builder.Property(x => x.RiskRate)
                .HasPrecision(5, 4)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.OwnsOne(x => x.VehicleValueAtQuote, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("vehicle_value_at_quote")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.RiskPremium, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("risk_premium")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.PurePremium, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("pure_premium")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.CommercialPremium, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("commercial_premium")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });
        }
    }
}
