using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Notifications;
using Pharmacy.Domain.Pharmacies;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class AvailabilitySubscriptionConfiguration : IEntityTypeConfiguration<AvailabilitySubscription>
{
    public void Configure(EntityTypeBuilder<AvailabilitySubscription> builder)
    {
        builder.ToTable("availability_subscriptions");
        builder.Ignore(s => s.IsActive);
        builder.HasIndex(s => new { s.ProductId, s.NotifiedAt });
        builder.HasIndex(s => new { s.UserId, s.ProductId, s.PharmacyId })
            .IsUnique()
            .HasFilter("notified_at IS NULL")
            .AreNullsDistinct(false);

        builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Product>().WithMany().HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<PharmacyStore>().WithMany().HasForeignKey(s => s.PharmacyId).OnDelete(DeleteBehavior.Cascade);
    }
}
