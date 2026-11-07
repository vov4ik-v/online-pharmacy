using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Infrastructure.Caching;
using Pharmacy.Infrastructure.Geo;
using Pharmacy.Infrastructure.Persistence;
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

        return services;
    }
}
