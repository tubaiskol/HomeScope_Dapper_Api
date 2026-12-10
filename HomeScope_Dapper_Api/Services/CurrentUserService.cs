using System.Globalization;
using System.Security.Claims;

namespace HomeScope_Dapper_Api.Services;

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public int? UserId => GetUserId(accessor.HttpContext?.User);

    // Authentication callbacks supply their principal before HttpContext.User is assigned.
    public int? GetUserId(ClaimsPrincipal? principal)
    {
        if (principal?.Identity?.IsAuthenticated != true)
            return null;

        var claims = principal.FindAll(ClaimTypes.NameIdentifier).Take(2).ToArray();
        if (claims.Length != 1)
            return null;

        return int.TryParse(claims[0].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var userId) && userId > 0
            ? userId
            : null;
    }
}
