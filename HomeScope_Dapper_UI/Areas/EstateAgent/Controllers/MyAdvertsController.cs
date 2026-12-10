using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Agent")]
    public class MyAdvertsController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(int? employeeId, CancellationToken cancellationToken)
        {
            var endpoint = employeeId.HasValue ? $"Products/by-employee/{employeeId.Value}" : "Products/mine";
            var result = await apiClient.GetResultAsync<List<ResultProductAdvertByEmployeeDto>>(endpoint, cancellationToken);
            if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized) return Unauthorized();
            if (result.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return StatusCode(403, "Access denied. Your account must be linked to your own active employee record.");
            return result.Value is { } adverts ? View(adverts) : StatusCode(502);
        }

        public IActionResult Inactive()
        {
            return View();
        }
    }
}
