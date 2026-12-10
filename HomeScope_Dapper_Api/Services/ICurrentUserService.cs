using System.Security.Claims;

namespace HomeScope_Dapper_Api.Services;

public interface ICurrentUserService
{
    int? UserId { get; }
    int? GetUserId(ClaimsPrincipal? principal);
}
