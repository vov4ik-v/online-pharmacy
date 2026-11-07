using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

/// <summary>
/// Ієрархія товарів зберігається в одній таблиці (Table-Per-Hierarchy):
/// колонка product_type визначає, який саме це клас: Medicine, Vitamin чи MedicalDevice.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasDiscriminator<string>("product_type")
            .HasValue<Medicine>(nameof(ProductType.Medicine))
            .HasValue<Vitamin>(nameof(ProductType.Vitamin))
            .HasValue<MedicalDevice>(nameof(ProductType.MedicalDevice));
        builder.Property("product_type").HasMaxLength(20);

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.ImageUrl).HasMaxLength(500);
        builder.Ignore(p => p.Type);

        builder.HasIndex(p => p.Name);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Manufacturer)
            .WithMany(m => m.Products)
            .HasForeignKey(p => p.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.Property(m => m.ActiveIngredient).HasMaxLength(200);
        builder.Property(m => m.DosageForm).HasMaxLength(100).HasColumnName("dosage_form");
        builder.Property(m => m.Strength).HasMaxLength(50);
    }
}

public class VitaminConfiguration : IEntityTypeConfiguration<Vitamin>
{
    public void Configure(EntityTypeBuilder<Vitamin> builder)
    {
        builder.Property(v => v.Composition).HasMaxLength(500);
        // Спільна колонка з Medicine.DosageForm
        builder.Property(v => v.DosageForm).HasMaxLength(100).HasColumnName("dosage_form");
    }
}

public class MedicalDeviceConfiguration : IEntityTypeConfiguration<MedicalDevice>
{
    public void Configure(EntityTypeBuilder<MedicalDevice> builder)
    {
        builder.Property(d => d.Purpose).HasMaxLength(300);
    }
}
