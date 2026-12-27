using HomeScope_Dapper_UI.Models.HomePage;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultFeatureComponentPartial(PublicCatalogRequestCache catalogCache) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var ct = HttpContext.RequestAborted;
            var productsTask = catalogCache.GetProductsWithCategoryAsync(ct);
            var categoriesTask = catalogCache.GetCategoriesAsync(ct);
            var locationsTask = catalogCache.GetPopularLocationsAsync(ct);

            await Task.WhenAll(productsTask, categoriesTask, locationsTask);

            var products = productsTask.Result ?? [];
            var categoriesFromApi = categoriesTask.Result ?? [];
            var locationsFromApi = locationsTask.Result ?? [];

            var categorySet = categoriesFromApi
                .Where(c => c.CategoryStatus && !string.IsNullOrWhiteSpace(c.CategoryName))
                .Select(c => c.CategoryName.Trim())
                .Concat(products
                    .Select(p => p.CategoryName?.Trim())
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Cast<string>())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var citySet = products
                .Select(p => p.City?.Trim())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Cast<string>()
                .Concat(locationsFromApi
                    .Select(l => l.CityName?.Trim())
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Cast<string>())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var topCategories = products
                .Where(p => !string.IsNullOrWhiteSpace(p.CategoryName))
                .GroupBy(p => p.CategoryName.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .Take(3)
                .Select(g => g.First().CategoryName.Trim())
                .ToList();

            if (topCategories.Count == 0)
            {
                topCategories = categorySet.Take(3).ToList();
            }

            var distinctProductCities = products
                .Select(p => p.City?.Trim())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            var model = new HeroFeatureViewModel
            {
                Categories = categorySet,
                Cities = citySet,
                TopCategories = topCategories,
                TotalListings = products.Count,
                CityCount = distinctProductCities > 0 ? distinctProductCities : locationsFromApi.Count,
                CategoryCount = categorySet.Count,
                DealsCount = products.Count(p => p.DealOfTheDay)
            };

            return View(model);
        }
    }
}
