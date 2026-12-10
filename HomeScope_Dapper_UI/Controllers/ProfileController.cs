using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using HomeScope_Dapper_UI.DTOs.AuthDTOs;
using HomeScope_Dapper_UI.Services;
using System.Net;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin,Agent,Member")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ProfileController(AdminApiClient apiClient, ICurrentUserService currentUser) : Controller
    {
        [HttpGet("/Profile")]
        [HttpGet("/Profile/{id:int}")]
        [HttpGet("/Profile/Index/{id:int?}")]
        public async Task<IActionResult> Index(int? id, int? userId, CancellationToken cancellationToken)
        {
            if (currentUser.UserId is not { } currentUserId)
                return Unauthorized();
            if ((id.HasValue && id.Value != currentUserId) || (userId.HasValue && userId.Value != currentUserId))
                return Forbid();

            var result = await apiClient.GetResultAsync<AccountProfileDto>("Account/me", cancellationToken);
            if (result.StatusCode == HttpStatusCode.Unauthorized) return Unauthorized();
            if (result.StatusCode == HttpStatusCode.Forbidden) return Forbid();
            return result.Value is { } profile ? View(profile) : StatusCode(StatusCodes.Status502BadGateway);
        }
    }
}
