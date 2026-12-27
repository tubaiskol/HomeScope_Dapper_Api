using HomeScope_Dapper_UI.Models.HomePage;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultProductListExploreCitiesComponentPartial(PublicCatalogRequestCache catalogCache) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var ct = HttpContext.RequestAborted;
            var locationsTask = catalogCache.GetPopularLocationsAsync(ct);
            var productsTask = catalogCache.GetProductsWithCategoryAsync(ct);

            await Task.WhenAll(locationsTask, productsTask);

            var locations = locationsTask.Result;
            if (locations is null)
            {
                return View(new List<ExploreCityItemViewModel>());
            }

            var countsByCity = (productsTask.Result ?? [])
                .Where(p => !string.IsNullOrWhiteSpace(p.City))
                .GroupBy(p => p.City.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

            var items = locations
                .Select(loc =>
                {
                    var cityKey = loc.CityName?.Trim() ?? string.Empty;
                    countsByCity.TryGetValue(cityKey, out var count);
                    return new ExploreCityItemViewModel
                    {
                        LocationId = loc.LocationID,
                        CityName = cityKey,
                        ImageUrl = loc.ImageUrl ?? string.Empty,
                        ListingCount = count
                    };
                })
                .ToList();

            return View(items);
        }
    }
}
