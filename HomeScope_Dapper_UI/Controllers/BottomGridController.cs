using System.Net;
using HomeScope_Dapper_UI.DTOs.BottomGridDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class BottomGridController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "BottomGrid";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultBottomGridDto>>(Endpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        public IActionResult CreateBottomGrid() => View();

        [HttpPost]
        public async Task<IActionResult> CreateBottomGrid(CreateBottomGridDto model, CancellationToken cancellationToken)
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
        public async Task<IActionResult> DeleteBottomGrid(int bottomGridId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{bottomGridId}", cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateBottomGrid(int bottomGridId, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdateBottomGridDto>($"{Endpoint}/{bottomGridId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBottomGrid(UpdateBottomGridDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Put, $"{Endpoint}/{model.BottomGridID}", cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }
    }
}
