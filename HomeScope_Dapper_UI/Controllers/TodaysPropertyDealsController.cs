using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TodaysPropertyDealsController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultProductDto>>("Products/with-category", cancellationToken);
            return result.Value is null
                ? View("AdminRequestError", result.ErrorMessage)
                : View(result.Value.Where(product => product.DealOfTheDay).ToList());
        }
    }
}
