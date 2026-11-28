using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Admin.Catalog;
using Pharmacy.Application.Admin.Marketing;
using Pharmacy.Application.Admin.Network;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Carts;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Notifications;
using Pharmacy.Application.Notifications.Handlers;
using Pharmacy.Application.Orders;
using Pharmacy.Application.Orders.Checkout;
using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Application.Orders.Validation;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Application.Prescriptions;
using Pharmacy.Application.Pricing;
using Pharmacy.Application.Reminders;
using Pharmacy.Application.Subscriptions;

namespace Pharmacy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IPharmacyService, PharmacyService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<ILoyaltyService, LoyaltyService>();

        services.AddScoped<IDeliveryStrategy, CourierDeliveryStrategy>();
        services.AddScoped<IDeliveryStrategy, PickupDeliveryStrategy>();
        services.AddScoped<IDeliveryStrategyResolver, DeliveryStrategyResolver>();

        services.AddSingleton<IOrderNumberGenerator, OrderNumberGenerator>();
        services.AddSingleton<ICheckoutValidator, CheckoutValidator>();
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<IOrderQueryService, OrderQueryService>();
        services.AddScoped<IOrderLifecycleService, OrderLifecycleService>();
        services.AddScoped<IRepeatOrderService, RepeatOrderService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IPharmacyStockService, PharmacyStockService>();
        services.AddScoped<IPrescriptionService, PrescriptionService>();

        services.AddScoped<IDomainEventPublisher, InProcessDomainEventPublisher>();
        services.AddScoped<IDomainEventHandler<OrderStatusChangedEvent>, OrderStatusNotificationHandler>();
        services.AddScoped<IDomainEventHandler<OrderStatusChangedEvent>, BonusAccrualHandler>();
        services.AddScoped<IDomainEventHandler<BonusAccruedEvent>, BonusAccruedNotificationHandler>();
        services.AddScoped<IDomainEventHandler<ProductBackInStockEvent>, BackInStockNotificationHandler>();
        services.AddScoped<IDomainEventHandler<PromotionStartedEvent>, PromotionStartedNotificationHandler>();

        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationSender, NotificationSender>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IReminderService, ReminderService>();
        services.AddScoped<IReminderProcessor, ReminderProcessor>();

        services.AddScoped<IAdminOrderService, AdminOrderService>();
        services.AddScoped<IAdminCatalogService, AdminCatalogService>();
        services.AddScoped<IAdminNetworkService, AdminNetworkService>();
        services.AddScoped<IAdminPromotionService, AdminPromotionService>();
        services.AddScoped<IAdminCustomerService, AdminCustomerService>();

        return services;
    }
}
