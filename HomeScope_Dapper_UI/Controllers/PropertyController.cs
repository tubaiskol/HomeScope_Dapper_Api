using System.Globalization;
using System.Net;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Models.Contact;
using HomeScope_Dapper_UI.Models.Property;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace HomeScope_Dapper_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    [AutoValidateAntiforgeryToken]
    public class PropertyController(AdminApiClient apiClient, PublicCatalogRequestCache catalogCache) : Controller
    {
        private const int DefaultPageSize = 9;

        [HttpGet("Property")]
        [HttpGet("Property/Index")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Index(
            string? q,
            string? category,
            string? city,
            string? type,
            bool dealsOnly = false,
            string? sort = "newest",
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            var queryTerm = q?.Trim();
            var categoryTerm = category?.Trim();
            var cityTerm = city?.Trim();
            var typeTerm = type?.Trim();
            var normalizedSort = NormalizeSort(sort);
            var requestedPage = page < 1 ? 1 : page;

            var queryParams = new Dictionary<string, string?>
            {
                ["page"] = requestedPage.ToString(CultureInfo.InvariantCulture),
                ["pageSize"] = DefaultPageSize.ToString(CultureInfo.InvariantCulture),
                ["sort"] = normalizedSort
            };
            if (!string.IsNullOrWhiteSpace(queryTerm)) queryParams["q"] = queryTerm;
            if (!string.IsNullOrWhiteSpace(categoryTerm)) queryParams["category"] = categoryTerm;
            if (!string.IsNullOrWhiteSpace(cityTerm)) queryParams["city"] = cityTerm;
            if (!string.IsNullOrWhiteSpace(typeTerm)) queryParams["type"] = typeTerm;
            if (dealsOnly) queryParams["dealsOnly"] = "true";

            var endpoint = QueryHelpers.AddQueryString("Products/search", queryParams);

            var searchTask = apiClient.GetResultAsync<PagedProductSearchResultDto>(endpoint, cancellationToken);
            var favoriteIdsTask = catalogCache.GetCurrentUserFavoriteIdsAsync(cancellationToken);
            await Task.WhenAll(searchTask, favoriteIdsTask);

            var result = searchTask.Result;
            var favoriteIds = favoriteIdsTask.Result;

            if (result.Value is not { } paged)
            {
                return View(new PropertyListingsViewModel
                {
                    Query = queryTerm,
                    Category = categoryTerm,
                    City = cityTerm,
                    Type = typeTerm,
                    DealsOnly = dealsOnly,
                    Sort = normalizedSort,
                    IsUnavailable = true
                });
            }

            var viewModel = new PropertyListingsViewModel
            {
                Items = paged.Items,
                FavoriteIds = favoriteIds,
                AvailableCategories = paged.AvailableCategories,
                AvailableCities = paged.AvailableCities,
                Query = queryTerm,
                Category = categoryTerm,
                City = cityTerm,
                Type = typeTerm,
                DealsOnly = dealsOnly,
                Sort = normalizedSort,
                CurrentPage = paged.CurrentPage,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount
            };

            return View(viewModel);
        }

        [HttpGet("Property/Details/{id:int:min(1)}")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var result = await LoadPropertyAsync(id, cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (result.Value is not { } product)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }

            var viewModel = await BuildDetailViewModelAsync(product, null, cancellationToken);
            return View(viewModel);
        }

        [HttpPost("Property/Details/{id:int:min(1)}")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Details(
            int id,
            [Bind(Prefix = "Inquiry")] ContactFormViewModel inquiry,
            CancellationToken cancellationToken)
        {
            var result = await LoadPropertyAsync(id, cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (result.Value is not { } product)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }

            inquiry.ReturnPropertyId = id;

            // Honeypot triggered: acknowledge silently without calling the API.
            if (!string.IsNullOrWhiteSpace(inquiry.Website))
            {
                TempData["InquirySuccess"] = "Your inquiry has been sent. Our team will follow up shortly.";
                return RedirectToAction(nameof(Details), "Property", new { id }, "inquiry");
            }

            if (!ModelState.IsValid)
            {
                var invalidViewModel = await BuildDetailViewModelAsync(product, inquiry, cancellationToken);
                return View(invalidViewModel);
            }

            var payload = new
            {
                Name = inquiry.Name.Trim(),
                Email = inquiry.Email.Trim(),
                Subject = inquiry.Subject.Trim(),
                Message = inquiry.Message.Trim(),
                SendDate = DateTime.UtcNow
            };

            var response = await apiClient.SendAsync(HttpMethod.Post, "Contact", cancellationToken, payload);
            if (response.IsSuccess)
            {
                TempData["InquirySuccess"] = "Your inquiry has been sent. An advisor will follow up with you soon.";
                return RedirectToAction(nameof(Details), "Property", new { id }, "inquiry");
            }

            if (response.ValidationErrors is { Count: > 0 })
            {
                foreach (var entry in response.ValidationErrors)
                {
                    foreach (var message in entry.Value)
                    {
                        ModelState.AddModelError($"Inquiry.{entry.Key}", message);
                    }
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Your inquiry could not be sent. Try again.");
            }

            var failedViewModel = await BuildDetailViewModelAsync(product, inquiry, cancellationToken);
            return View(failedViewModel);
        }

        [HttpGet("Property/DetailsContent/{id:int:min(1)}")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> DetailsContent(int id, CancellationToken cancellationToken)
        {
            var result = await LoadPropertyAsync(id, cancellationToken);
            return result.Value is not null || result.StatusCode == HttpStatusCode.NotFound
                ? PartialView("_PropertyDetails", result.Value)
                : StatusCode(StatusCodes.Status502BadGateway);
        }

        private async Task<PropertyDetailPageViewModel> BuildDetailViewModelAsync(
            ResultProductDto product,
            ContactFormViewModel? existingInquiry,
            CancellationToken cancellationToken)
        {
            var allProductsTask = catalogCache.GetProductsWithCategoryAsync(cancellationToken);
            var favoriteIdsTask = catalogCache.GetCurrentUserFavoriteIdsAsync(cancellationToken);
            await Task.WhenAll(allProductsTask, favoriteIdsTask);

            var allProducts = allProductsTask.Result ?? [];
            var favoriteIds = favoriteIdsTask.Result;
            var similar = allProducts
                .Where(p => p.ProductId != product.ProductId)
                .OrderByDescending(p => string.Equals(p.City?.Trim(), product.City?.Trim(), StringComparison.OrdinalIgnoreCase)
                    && string.Equals(p.CategoryName?.Trim(), product.CategoryName?.Trim(), StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(p => string.Equals(p.City?.Trim(), product.City?.Trim(), StringComparison.OrdinalIgnoreCase)
                    || string.Equals(p.CategoryName?.Trim(), product.CategoryName?.Trim(), StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(p => p.ProductId)
                .Take(3)
                .ToList();

            var defaultSubject = $"Inquiry: {product.Title}";
            if (defaultSubject.Length > 150)
            {
                defaultSubject = defaultSubject[..150];
            }

            var inquiry = existingInquiry ?? new ContactFormViewModel
            {
                Subject = defaultSubject,
                ReturnPropertyId = product.ProductId
            };

            return new PropertyDetailPageViewModel
            {
                Product = product,
                IsFavorite = favoriteIds.Contains(product.ProductId),
                FavoriteIds = favoriteIds,
                SimilarListings = similar,
                Inquiry = inquiry
            };
        }

        private Task<AdminApiResult<ResultProductDto>> LoadPropertyAsync(int id, CancellationToken cancellationToken)
            => apiClient.GetResultAsync<ResultProductDto>($"Products/{id}/with-category", cancellationToken);

        private static string NormalizeSort(string? sort) => sort?.Trim().ToLowerInvariant() switch
        {
            "price_asc" => "price_asc",
            "price_desc" => "price_desc",
            _ => "newest"
        };
    }
}
