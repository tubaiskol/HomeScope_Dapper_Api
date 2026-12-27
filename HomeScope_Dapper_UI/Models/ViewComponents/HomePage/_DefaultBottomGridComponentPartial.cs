using HomeScope_Dapper_UI.DTOs.BottomGridDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultBottomGridComponentPartial(AdminApiClient apiClient) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bottomgrids = await apiClient.GetAsync<List<ResultBottomGridDto>>("BottomGrid", HttpContext.RequestAborted);
            return View(bottomgrids);
        }
    }
}
