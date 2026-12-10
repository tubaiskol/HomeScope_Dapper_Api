using System.Net;
using HomeScope_Dapper_UI.DTOs.ServiceDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class ServiceController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "Service";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultServiceDto>>(Endpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        public IActionResult CreateService() => View();

        [HttpPost]
        public async Task<IActionResult> CreateService(CreateServiceDto model, CancellationToken cancellationToken)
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
        public async Task<IActionResult> DeleteService(int serviceId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{serviceId}", cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateService(int serviceId, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdateServiceDto>($"{Endpoint}/{serviceId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateService(UpdateServiceDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Put, $"{Endpoint}/{model.ServiceID}", cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }
    }
}
