using Microsoft.AspNetCore.Authorization;
using Pharmacy.Domain.Users;
using Pharmacy.Infrastructure.Auth;

namespace Pharmacy.Api.Infrastructure;

public static class AuthPolicies
{
    public const string Customer = "CustomerOnly";
    public const string Pharmacist = "PharmacistOnly";
    public const string Admin = "AdminOnly";
    public const string Staff = "Staff";

    public static AuthorizationBuilder AddAppPolicies(this AuthorizationBuilder builder) => builder
        .AddPolicy(Customer, p => p.RequireRole(nameof(UserRole.Customer)))
        .AddPolicy(Admin, p => p.RequireRole(nameof(UserRole.Admin)))
        .AddPolicy(Staff, p => p.RequireRole(nameof(UserRole.Pharmacist), nameof(UserRole.Admin)))
        .AddPolicy(Pharmacist, p => p
            .RequireRole(nameof(UserRole.Pharmacist))
            .RequireClaim(AppClaims.PharmacyId));
}
