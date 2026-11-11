using System.Security.Claims;
using Pharmacy.Application.Orders;
using Pharmacy.Domain.Users;
using Pharmacy.Infrastructure.Auth;

namespace Pharmacy.Api.Infrastructure;

public static class CurrentUserExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(AppClaims.UserId), out var id)
            ? id
            : throw new InvalidOperationException("У токені немає ідентифікатора користувача.");

    public static int GetPharmacyId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(AppClaims.PharmacyId), out var id)
            ? id
            : throw new InvalidOperationException("У токені немає аптеки фармацевта.");

    public static int? FindPharmacyId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(AppClaims.PharmacyId), out var id) ? id : null;

    public static StaffActor ToStaffActor(this ClaimsPrincipal principal) =>
        new(principal.GetUserId(), principal.FindPharmacyId(), principal.IsInRole(nameof(UserRole.Admin)));
}
