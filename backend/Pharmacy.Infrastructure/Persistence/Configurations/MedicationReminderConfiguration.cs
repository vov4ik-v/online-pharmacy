using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Notifications;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class MedicationReminderConfiguration : IEntityTypeConfiguration<MedicationReminder>
{
    public void Configure(EntityTypeBuilder<MedicationReminder> builder)
    {
        builder.ToTable("medication_reminders", t =>
            t.HasCheckConstraint("ck_medication_reminders_interval",
                $"interval_days BETWEEN {MedicationReminder.MinIntervalDays} AND {MedicationReminder.MaxIntervalDays}"));

        builder.Property(r => r.Note).HasMaxLength(300);
        builder.HasIndex(r => new { r.IsActive, r.NextRemindAt });
        builder.HasIndex(r => new { r.UserId, r.ProductId }).IsUnique();

        builder.HasOne<User>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Product>().WithMany().HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Cascade);
    }
}
