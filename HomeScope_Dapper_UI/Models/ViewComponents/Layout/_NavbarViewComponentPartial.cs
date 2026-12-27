using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.Layout
{
    public class _NavbarViewComponentPartial(PublicCatalogRequestCache catalogCache) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var savedCount = User.Identity?.IsAuthenticated == true
                ? (await catalogCache.GetCurrentUserFavoriteIdsAsync(HttpContext.RequestAborted)).Count
                : 0;

            ViewBag.SavedCount = savedCount;
            return View();
        }
    }
}
