using Microsoft.AspNetCore.Authorization;
using Pharmacy.Domain.Users;

namespace Pharmacy.Api.Infrastructure;

public static class AuthPolicies
{
    public const string Customer = "CustomerOnly";
    public const string Admin = "AdminOnly";

    public static AuthorizationBuilder AddAppPolicies(this AuthorizationBuilder builder) => builder
        .AddPolicy(Customer, p => p.RequireRole(nameof(UserRole.Customer)))
        .AddPolicy(Admin, p => p.RequireRole(nameof(UserRole.Admin)));
}
