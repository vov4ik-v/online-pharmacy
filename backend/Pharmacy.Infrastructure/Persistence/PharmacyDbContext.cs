using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Pharmacies;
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PharmacyDbContext).Assembly);
    }
}
