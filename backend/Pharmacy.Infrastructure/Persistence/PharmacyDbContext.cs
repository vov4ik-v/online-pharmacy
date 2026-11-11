using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Notifications;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;
using Pharmacy.Domain.Prescriptions;
using Pharmacy.Domain.Promotions;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence;

public class PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Vitamin> Vitamins => Set<Vitamin>();
    public DbSet<MedicalDevice> MedicalDevices => Set<MedicalDevice>();
    public DbSet<PharmacyStore> Pharmacies => Set<PharmacyStore>();
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<User> Users => Set<User>();
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<LoyaltyCard> LoyaltyCards => Set<LoyaltyCard>();
    public DbSet<BonusTransaction> BonusTransactions => Set<BonusTransaction>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusChange> OrderStatusChanges => Set<OrderStatusChange>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AvailabilitySubscription> AvailabilitySubscriptions => Set<AvailabilitySubscription>();
    public DbSet<MedicationReminder> MedicationReminders => Set<MedicationReminder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PharmacyDbContext).Assembly);
    }
}
