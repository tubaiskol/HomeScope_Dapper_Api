using System.Security.Claims;

namespace HomeScope_Dapper_UI.Services;

public interface ICurrentUserService
{
    int? UserId { get; }
    int? GetUserId(ClaimsPrincipal? principal);
}
