using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CatalogService>();
        services.AddScoped<IPharmacyService, PharmacyService>();
        return services;
    }
}
