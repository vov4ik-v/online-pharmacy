using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Admin;
using Pharmacy.Application.Admin.Catalog;
using Pharmacy.Application.Admin.Marketing;
using Pharmacy.Application.Admin.Network;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Carts;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Loyalty.Factories;
using Pharmacy.Application.Notifications;
using Pharmacy.Application.Notifications.Handlers;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Application.Orders;
using Pharmacy.Application.Orders.Checkout;
using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Application.Orders.Validation;
using Pharmacy.Application.Prescriptions;
using Pharmacy.Application.Pricing;
using Pharmacy.Application.Reminders;
using Pharmacy.Application.Reports;
using Pharmacy.Application.Subscriptions;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CatalogService>();
        services.AddScoped<IPharmacyService, PharmacyService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserQueryService, UserQueryService>();
        services.AddScoped<ICartService, CartService>();

        services.AddSingleton<ILoyaltyPolicyFactory, RegularLoyaltyPolicyFactory>();
        services.AddSingleton<ILoyaltyPolicyFactory, SocialLoyaltyPolicyFactory>();
        services.AddSingleton<ILoyaltyPolicyFactory, PremiumLoyaltyPolicyFactory>();
        services.AddSingleton<ILoyaltyPolicyFactoryProvider, LoyaltyPolicyFactoryProvider>();
        services.AddScoped<ILoyaltyService, LoyaltyService>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IOrderNumberGenerator, OrderNumberGenerator>();
        services.AddSingleton<IOrderBuilderFactory, OrderBuilderFactory>();

        services.AddScoped<IDeliveryStrategy, CourierDeliveryStrategy>();
        services.AddScoped<IDeliveryStrategy, PickupDeliveryStrategy>();
        services.AddScoped<IDeliveryStrategyResolver, DeliveryStrategyResolver>();

        services.AddScoped<IPricingService, PricingService>();
        services.AddSingleton<ICheckoutValidator, CheckoutValidator>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IPharmacyStockService, PharmacyStockService>();
        services.AddScoped<ICheckoutFacade, CheckoutFacade>();
        services.AddScoped<IOrderQueryService, OrderQueryService>();
        services.AddScoped<IOrderLifecycleService, OrderLifecycleService>();
        services.AddScoped<IStaffOrderService, StaffOrderService>();
        services.AddScoped<IRepeatOrderService, RepeatOrderService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<NotificationSenderFactory, InAppNotificationSenderFactory>();
        services.AddScoped<INotificationDispatcher, NotificationDispatcher>();
        services.AddScoped<IDomainEventPublisher, InProcessDomainEventPublisher>();
        services.AddScoped<IDomainEventHandler<OrderStatusChangedEvent>, OrderStatusNotificationHandler>();
        services.AddScoped<IDomainEventHandler<OrderStatusChangedEvent>, BonusAccrualHandler>();
        services.AddScoped<IDomainEventHandler<BonusAccruedEvent>, BonusAccruedNotificationHandler>();
        services.AddScoped<IDomainEventHandler<ProductBackInStockEvent>, BackInStockNotificationHandler>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IReminderService, ReminderService>();
        services.AddScoped<IPrescriptionService, PrescriptionService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<IAdminCatalogService, AdminCatalogService>();
        services.AddScoped<IAdminNetworkService, AdminNetworkService>();
        services.AddScoped<IAdminPromotionService, AdminPromotionService>();
        services.AddScoped<IAdminCustomerService, AdminCustomerService>();

        services.AddTransient<IReport, SalesReport>();
        services.AddTransient<IReport, TopProductsReport>();
        services.AddTransient<IReport, LowStockReport>();
        services.AddTransient<IReport, LoyaltyReport>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IDomainEventHandler<PromotionStartedEvent>, PromotionStartedNotificationHandler>();
        services.AddScoped<IReminderProcessor, ReminderProcessor>();
        return services;
    }
}
