using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Prescriptions;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("prescriptions", t =>
            t.HasCheckConstraint("ck_prescriptions_dates", "valid_until >= issued_on"));

        builder.Property(p => p.Number).HasMaxLength(50).IsRequired();
        builder.Property(p => p.DoctorName).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Note).HasMaxLength(500);
        builder.Property(p => p.ReviewComment).HasMaxLength(300);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(p => new { p.UserId, p.Number }).IsUnique();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
