using Microsoft.AspNetCore.Mvc;

using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;

namespace HomeScope_Dapper_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public class DefaultController(AdminApiClient apiClient) : Controller
    {
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Deals(CancellationToken cancellationToken)
        {
            var deals = await apiClient.GetAsync<List<ResultProductDto>>("Products/deals", cancellationToken);
            return deals is not null
                ? PartialView("_DealCards", deals)
                : StatusCode(StatusCodes.Status502BadGateway);
        }
    }
}
