using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> builder)
    {
        builder.ToTable("manufacturers");
        builder.Property(m => m.Name).HasMaxLength(150).IsRequired();
        builder.Property(m => m.Country).HasMaxLength(80);
        builder.HasIndex(m => m.Name).IsUnique();
    }
}
