using System.Net;
using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class CategoryController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "Categories";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultCategoryDto>>(Endpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        public IActionResult CreateCategory() => View();

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto model, CancellationToken cancellationToken)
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
        public async Task<IActionResult> DeleteCategory(int categoryId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{categoryId}", cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int categoryId, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdateCategoryDto>($"{Endpoint}/{categoryId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Put, $"{Endpoint}/{model.CategoryId}", cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }
    }
}
