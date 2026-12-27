using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultHomePageProductList(PublicCatalogRequestCache catalogCache) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var ct = HttpContext.RequestAborted;
            var productsTask = catalogCache.GetProductsWithCategoryAsync(ct);
            var favoriteIdsTask = catalogCache.GetCurrentUserFavoriteIdsAsync(ct);

            await Task.WhenAll(productsTask, favoriteIdsTask);
            ViewBag.FavoriteIds = favoriteIdsTask.Result;
            return View(productsTask.Result);
        }
    }
}
