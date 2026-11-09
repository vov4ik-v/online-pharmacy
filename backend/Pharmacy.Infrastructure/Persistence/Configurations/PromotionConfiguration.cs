using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Promotions;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("promotions", t =>
        {
            t.HasCheckConstraint("ck_promotions_percent", "discount_percent > 0 AND discount_percent <= 90");
            t.HasCheckConstraint("ck_promotions_period", "ends_at > starts_at");
            t.HasCheckConstraint("ck_promotions_target", "product_id IS NULL OR category_id IS NULL");
        });

        builder.Property(p => p.Title).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.DiscountPercent).HasPrecision(5, 2);
        builder.HasIndex(p => new { p.StartsAt, p.EndsAt });

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
