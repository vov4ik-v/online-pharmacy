using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Admin;
using Pharmacy.Application.Admin.Catalog;
using Pharmacy.Application.Admin.Marketing;
using Pharmacy.Application.Admin.Network;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Carts;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Notifications;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Application.Orders;
using Pharmacy.Application.Payments;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Application.Prescriptions;
using Pharmacy.Application.Pricing;
using Pharmacy.Application.Reminders;
using Pharmacy.Application.Reports;
using Pharmacy.Application.Subscriptions;
using Pharmacy.Infrastructure.Auth;
using Pharmacy.Infrastructure.Background;
using Pharmacy.Infrastructure.Caching;
using Pharmacy.Infrastructure.Geo;
using Pharmacy.Infrastructure.Notifications;
using Pharmacy.Infrastructure.Payments;
using Pharmacy.Infrastructure.Payments.FakeBank;
using Pharmacy.Infrastructure.Persistence;
using Pharmacy.Infrastructure.Persistence.Queries;
using Pharmacy.Infrastructure.Persistence.Repositories;

namespace Pharmacy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Не задано рядок підключення ConnectionStrings:Default.");

        services.AddDbContext<PharmacyDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());

        services.AddMemoryCache();

        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<IPharmacyRepository, PharmacyRepository>();
        services.AddScoped<ICatalogService, CachedCatalogService>();
        services.AddSingleton<IGeoDistanceCalculator, GeolocationDistanceAdapter>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasherAdapter>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ILoyaltyRepository, LoyaltyRepository>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<NotificationSenderFactory, EmailNotificationSenderFactory>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IReminderRepository, ReminderRepository>();
        services.AddScoped<IAdminDashboardQuery, AdminDashboardQuery>();
        services.AddScoped<IAdminCatalogRepository, AdminCatalogRepository>();
        services.AddScoped<IAdminNetworkRepository, AdminNetworkRepository>();
        services.AddScoped<IAdminCustomerQuery, AdminCustomerQuery>();
        services.AddScoped<IReportDataSource, ReportDataSource>();
        services.AddSingleton<ICatalogCacheInvalidator, CatalogCacheInvalidator>();
        services.AddHostedService<ReminderWorker>();

        services.AddSingleton<FakeBankClient>();
        services.AddScoped<IPaymentGateway, FakeBankPaymentGatewayAdapter>();

        return services;
    }
}
