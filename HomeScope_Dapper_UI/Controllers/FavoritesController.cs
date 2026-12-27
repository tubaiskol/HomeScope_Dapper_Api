using System.Net;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Models.Property;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize(Roles = "Member,Agent,Admin")]
    [AutoValidateAntiforgeryToken]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class FavoritesController(AdminApiClient apiClient) : Controller
    {
        [HttpGet("/Favorites")]
        public async Task<IActionResult> Index(string? type, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultProductDto>>("Favorites/mine", cancellationToken);
            if (result.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Unauthorized();
            }

            if (result.StatusCode == HttpStatusCode.Forbidden)
            {
                return Forbid();
            }

            if (result.Value is null)
            {
                return View(new FavoritesPageViewModel
                {
                    IsUnavailable = true,
                    ErrorMessage = result.ErrorMessage
                });
            }

            var allSaved = result.Value;
            var normalizedType = NormalizeType(type);
            var filtered = normalizedType is null
                ? allSaved
                : allSaved
                    .Where(item => string.Equals(item.Type?.Trim(), normalizedType, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var saleCount = allSaved.Count(item =>
                string.Equals(item.Type?.Trim(), "For Sale", StringComparison.OrdinalIgnoreCase));
            var rentCount = allSaved.Count(item =>
                string.Equals(item.Type?.Trim(), "For Rent", StringComparison.OrdinalIgnoreCase));

            var viewModel = new FavoritesPageViewModel
            {
                Items = filtered,
                TotalCount = allSaved.Count,
                SaleCount = saleCount,
                RentCount = rentCount,
                ActiveType = normalizedType
            };

            return View(viewModel);
        }

        [HttpPost("/Favorites/Toggle/{productId:int:min(1)}")]
        public async Task<IActionResult> Toggle(
            int productId,
            bool isFavorite,
            string? returnUrl,
            CancellationToken cancellationToken)
        {
            var method = isFavorite ? HttpMethod.Delete : HttpMethod.Post;
            var result = await apiClient.SendAsync(method, $"Favorites/{productId}", cancellationToken);
            var isAjax = string.Equals(
                Request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.OrdinalIgnoreCase);

            if (!result.IsSuccess)
            {
                var errorMessage = result.ErrorMessage ?? "Could not update saved properties. Try again.";
                if (isAjax)
                {
                    var statusCode = (int)(result.StatusCode ?? HttpStatusCode.BadGateway);
                    return StatusCode(statusCode, new { error = errorMessage });
                }

                TempData["FavoriteError"] = errorMessage;
            }
            else if (isAjax)
            {
                var ids = await apiClient.GetAsync<List<int>>("Favorites/mine/ids", cancellationToken);
                var nowSaved = !isFavorite;
                return Ok(new
                {
                    saved = nowSaved,
                    productId,
                    count = ids?.Count
                });
            }

            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
        }

        private static string? NormalizeType(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value.Trim();
            if (string.Equals(trimmed, "For Sale", StringComparison.OrdinalIgnoreCase))
            {
                return "For Sale";
            }

            if (string.Equals(trimmed, "For Rent", StringComparison.OrdinalIgnoreCase))
            {
                return "For Rent";
            }

            return null;
        }
    }
}
