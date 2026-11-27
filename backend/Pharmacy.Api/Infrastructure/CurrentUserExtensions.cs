using System.Security.Claims;
using Pharmacy.Infrastructure.Auth;

namespace Pharmacy.Api.Infrastructure;

public static class CurrentUserExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(AppClaims.UserId), out var id)
            ? id
            : throw new InvalidOperationException("У токені немає ідентифікатора користувача.");
}
