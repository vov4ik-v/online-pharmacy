using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("stocks", t =>
        {
            t.HasCheckConstraint("ck_stocks_quantity", "quantity >= 0");
            t.HasCheckConstraint("ck_stocks_reserved", "reserved >= 0 AND reserved <= quantity");
        });

        // Складений ключ: один запис на пару «аптека, товар»
        builder.HasKey(s => new { s.PharmacyId, s.ProductId });

        builder.HasOne(s => s.Pharmacy)
            .WithMany(p => p.Stocks)
            .HasForeignKey(s => s.PharmacyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Product)
            .WithMany(p => p.Stocks)
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(s => s.Available);
    }
}
