using System.Net;
using HomeScope_Dapper_UI.DTOs.PopularLocationDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class PopularLocationController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "PopularLocation";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultPopularLocationDto>>(Endpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        public IActionResult CreatePopularLocation() => View();

        [HttpPost]
        public async Task<IActionResult> CreatePopularLocation(CreatePopularLocationDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Post, Endpoint, cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeletePopularLocation(int locationId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{locationId}", cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdatePopularLocation(int locationId, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdatePopularLocationDto>($"{Endpoint}/{locationId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePopularLocation(UpdatePopularLocationDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Put, $"{Endpoint}/{model.LocationID}", cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }
    }
}
