using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using HomeScope_Dapper_UI.Services;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultDiscountDayComponentPartial(AdminApiClient apiClient) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var deals = await apiClient.GetAsync<List<ResultProductDto>>("Products/deals", HttpContext.RequestAborted);
            return View(deals);
        }
    }
}
