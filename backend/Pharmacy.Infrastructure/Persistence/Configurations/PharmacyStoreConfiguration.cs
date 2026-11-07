using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class PharmacyStoreConfiguration : IEntityTypeConfiguration<PharmacyStore>
{
    public void Configure(EntityTypeBuilder<PharmacyStore> builder)
    {
        builder.ToTable("pharmacies");
        builder.Property(p => p.Name).HasMaxLength(150).IsRequired();
        builder.Property(p => p.City).HasMaxLength(80).IsRequired();
        builder.Property(p => p.Address).HasMaxLength(250).IsRequired();
        builder.Property(p => p.Phone).HasMaxLength(30);
        builder.Property(p => p.OpeningHours).HasMaxLength(100);
        builder.Ignore(p => p.Location);
    }
}
