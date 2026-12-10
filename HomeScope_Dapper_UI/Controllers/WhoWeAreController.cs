using System.Net;
using HomeScope_Dapper_UI.DTOs.WhoWeAreDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class WhoWeAreController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "WhoWeAre";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultWhoWeAreDto>>(Endpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        public IActionResult CreateWhoWeAre() => View();

        [HttpPost]
        public async Task<IActionResult> CreateWhoWeAre(CreateWhoWeAreDto model, CancellationToken cancellationToken)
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
        public async Task<IActionResult> DeleteWhoWeAre(int whoWeAreDetailId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{whoWeAreDetailId}", cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateWhoWeAre(int whoWeAreDetailId, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdateWhoWeAreDto>($"{Endpoint}/{whoWeAreDetailId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateWhoWeAre(UpdateWhoWeAreDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Put, $"{Endpoint}/{model.WhoWeAreDetailId}", cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }
    }
}
