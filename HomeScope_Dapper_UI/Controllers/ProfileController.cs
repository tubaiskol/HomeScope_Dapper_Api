using System.Net;
using HomeScope_Dapper_UI.DTOs.AuthDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Models.Profile;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

            var profileTask = apiClient.GetResultAsync<AccountProfileDto>("Account/me", cancellationToken);
            var favoritesTask = apiClient.GetResultAsync<List<ResultProductDto>>("Favorites/mine", cancellationToken);

            await Task.WhenAll(profileTask, favoritesTask);

            var result = profileTask.Result;
            if (result.StatusCode == HttpStatusCode.Unauthorized) return Unauthorized();
            if (result.StatusCode == HttpStatusCode.Forbidden) return Forbid();
            if (result.Value is not { } profile)
                return StatusCode(StatusCodes.Status502BadGateway);

            var favoritesResult = favoritesTask.Result;
            var viewModel = new ProfilePageViewModel
            {
                Profile = profile,
                SavedProperties = favoritesResult.Value ?? [],
                FavoritesUnavailable = favoritesResult.Value is null
            };

            return View(viewModel);
        }
    }
}
