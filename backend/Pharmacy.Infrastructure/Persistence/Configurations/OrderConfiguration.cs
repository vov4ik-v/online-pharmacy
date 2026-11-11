using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders", t =>
        {
            t.HasCheckConstraint("ck_orders_amounts",
                "subtotal >= 0 AND discount >= 0 AND delivery_fee >= 0 AND bonuses_redeemed >= 0 AND bonuses_to_accrue >= 0 AND total >= 0");
            t.HasCheckConstraint("ck_orders_delivery",
                "(delivery_method = 'Courier' AND delivery_address IS NOT NULL) OR (delivery_method = 'Pickup' AND pickup_pharmacy_id IS NOT NULL)");
        });

        builder.Property(o => o.Number).HasMaxLength(20).IsRequired();
        builder.HasIndex(o => o.Number).IsUnique();
        builder.HasIndex(o => new { o.UserId, o.CreatedAt });
        builder.HasIndex(o => o.Status);

        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.CustomerCategory).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Comment).HasMaxLength(500);
        builder.Property(o => o.CancellationReason).HasMaxLength(300);
        builder.Ignore(o => o.State);
        builder.Ignore(o => o.AvailableActions);
        builder.Ignore(o => o.CustomerCanCancel);
        builder.Ignore(o => o.IsDraft);

        builder.HasMany(o => o.History)
            .WithOne()
            .HasForeignKey(h => h.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(o => o.History).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(o => o.Subtotal).HasPrecision(10, 2);
        builder.Property(o => o.Discount).HasPrecision(10, 2);
        builder.Property(o => o.DeliveryFee).HasPrecision(10, 2);
        builder.Property(o => o.BonusesRedeemed).HasPrecision(10, 2);
        builder.Property(o => o.BonusesToAccrue).HasPrecision(10, 2);
        builder.Property(o => o.Total).HasPrecision(10, 2);

        builder.OwnsOne(o => o.Delivery, d =>
        {
            d.Property(x => x.Method).HasColumnName("delivery_method").HasConversion<string>().HasMaxLength(20);
            d.Property(x => x.City).HasColumnName("delivery_city").HasMaxLength(80);
            d.Property(x => x.Address).HasColumnName("delivery_address").HasMaxLength(250);
            d.Property(x => x.PharmacyId).HasColumnName("pickup_pharmacy_id");
            d.Property(x => x.RecipientName).HasColumnName("recipient_name").HasMaxLength(150);
            d.Property(x => x.RecipientPhone).HasColumnName("recipient_phone").HasMaxLength(30);
            d.HasOne<PharmacyStore>()
                .WithMany()
                .HasForeignKey(x => x.PharmacyId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        builder.Navigation(o => o.Delivery).IsRequired();
        builder.Ignore(o => o.RequiresPrescription);

        builder.HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Prescription)
            .WithMany()
            .HasForeignKey(o => o.PrescriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(o => o.Payment)
            .WithOne()
            .HasForeignKey<Payment>(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items", t =>
        {
            t.HasCheckConstraint("ck_order_items_quantity", "quantity > 0");
            t.HasCheckConstraint("ck_order_items_discount", "discount >= 0 AND discount <= unit_price * quantity");
        });

        builder.Property(i => i.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.UnitPrice).HasPrecision(10, 2);
        builder.Property(i => i.Discount).HasPrecision(10, 2);
        builder.Ignore(i => i.LineTotal);

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");
        builder.HasIndex(p => p.OrderId).IsUnique();
        builder.Property(p => p.Method).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Amount).HasPrecision(10, 2);
        builder.Property(p => p.TransactionId).HasMaxLength(100);
        builder.Property(p => p.FailureReason).HasMaxLength(300);
    }
}

public class OrderStatusChangeConfiguration : IEntityTypeConfiguration<OrderStatusChange>
{
    public void Configure(EntityTypeBuilder<OrderStatusChange> builder)
    {
        builder.ToTable("order_status_changes");
        builder.Property(h => h.FromStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.ToStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Comment).HasMaxLength(300);
        builder.HasIndex(h => new { h.OrderId, h.ChangedAt });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
