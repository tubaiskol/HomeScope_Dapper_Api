using HomeScope_Dapper_UI.DTOs.ServiceDTOs;
using HomeScope_Dapper_UI.DTOs.WhoWeAreDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultWhoWeAreComponentPartial(AdminApiClient apiClient) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var ct = HttpContext.RequestAborted;
            var whoWeAreTask = apiClient.GetAsync<List<ResultWhoWeAreDto>>("WhoWeAre", ct);
            var servicesTask = apiClient.GetAsync<List<ResultServiceDto>>("Service", ct);

            await Task.WhenAll(whoWeAreTask, servicesTask);

            var first = whoWeAreTask.Result?.FirstOrDefault();
            ViewBag.title = first?.Title;
            ViewBag.subtitle = first?.Subtitle;
            ViewBag.description1 = first?.Description1;
            ViewBag.description2 = first?.Description2;

            return View(servicesTask.Result);
        }
    }
}
