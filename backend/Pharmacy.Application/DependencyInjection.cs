using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Carts;
using Pharmacy.Application.Catalog;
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
        return services;
    }
}
