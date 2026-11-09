using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public class LoyaltyCardConfiguration : IEntityTypeConfiguration<LoyaltyCard>
{
    public void Configure(EntityTypeBuilder<LoyaltyCard> builder)
    {
        builder.ToTable("loyalty_cards", t =>
            t.HasCheckConstraint("ck_loyalty_cards_balance", "bonus_balance >= 0"));

        builder.Property(c => c.CardNumber).HasMaxLength(LoyaltyCard.NumberLength).IsFixedLength().IsRequired();
        builder.HasIndex(c => c.CardNumber).IsUnique();
        builder.HasIndex(c => c.UserId).IsUnique();

        builder.Property(c => c.Category).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.BonusBalance).HasPrecision(10, 2);

        builder.HasOne<User>()
            .WithOne(u => u.LoyaltyCard)
            .HasForeignKey<LoyaltyCard>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Transactions)
            .WithOne()
            .HasForeignKey(t => t.LoyaltyCardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Transactions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class BonusTransactionConfiguration : IEntityTypeConfiguration<BonusTransaction>
{
    public void Configure(EntityTypeBuilder<BonusTransaction> builder)
    {
        builder.ToTable("bonus_transactions", t =>
        {
            t.HasCheckConstraint("ck_bonus_transactions_amount_sign",
                "(type = 'Accrual' AND amount > 0) OR (type = 'Redemption' AND amount < 0)");
            t.HasCheckConstraint("ck_bonus_transactions_balance", "balance_after >= 0");
        });

        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Amount).HasPrecision(10, 2);
        builder.Property(t => t.BalanceAfter).HasPrecision(10, 2);
        builder.Property(t => t.Description).HasMaxLength(200).IsRequired();

        builder.HasIndex(t => new { t.LoyaltyCardId, t.CreatedAt });

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(t => t.OrderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
