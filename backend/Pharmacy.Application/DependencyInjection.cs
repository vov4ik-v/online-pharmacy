using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Carts;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Loyalty.Factories;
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
        return services;
    }
}
