using System.Net;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public class PropertyController(AdminApiClient apiClient) : Controller
    {
        [HttpGet("Property/Details/{id:int:min(1)}")]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var result = await LoadPropertyAsync(id, cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is { } product ? View(product) : StatusCode(StatusCodes.Status502BadGateway);
        }

        [HttpGet("Property/DetailsContent/{id:int:min(1)}")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> DetailsContent(int id, CancellationToken cancellationToken)
        {
            var result = await LoadPropertyAsync(id, cancellationToken);
            return result.Value is not null || result.StatusCode == HttpStatusCode.NotFound
                ? PartialView("_PropertyDetails", result.Value)
                : StatusCode(StatusCodes.Status502BadGateway);
        }

        private Task<AdminApiResult<ResultProductDto>> LoadPropertyAsync(int id, CancellationToken cancellationToken)
            => apiClient.GetResultAsync<ResultProductDto>($"Products/{id}/with-category", cancellationToken);
    }
}
