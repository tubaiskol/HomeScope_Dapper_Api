using System.Net;
using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    [Authorize(Roles = "Agent")]
    [AutoValidateAntiforgeryToken]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class AgentProductController(AdminApiClient apiClient) : Controller
    {
        [HttpGet]
        public IActionResult Index()
            => RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" });

        [HttpGet]
        public async Task<IActionResult> CreateProduct(CancellationToken cancellationToken)
        {
            await LoadCategoriesAsync(cancellationToken);
            return View(new CreateProductDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto model, CancellationToken cancellationToken)
        {
            model.DealOfTheDay = false;

            if (ModelState.IsValid)
            {
                var result = await apiClient.SendAsync(HttpMethod.Post, "Products/mine", cancellationToken, model);
                if (result.IsSuccess)
                {
                    TempData["ProductMessage"] = "Property created successfully.";
                    return RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" });
                }

                if (result.StatusCode == HttpStatusCode.Unauthorized) return Unauthorized();
                if (result.StatusCode == HttpStatusCode.Forbidden)
                    return StatusCode(StatusCodes.Status403Forbidden, "Access denied. Your account must be linked to an active employee record.");

                result.AddErrorsTo(ModelState);
            }

            await LoadCategoriesAsync(cancellationToken, model.CategoryId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int productId, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdateProductDto>($"Products/mine/{productId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.Unauthorized) return Unauthorized();
            if (result.StatusCode == HttpStatusCode.Forbidden) return Forbid();
            if (result.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (result.Value is not { } product)
                return StatusCode(StatusCodes.Status502BadGateway);

            await LoadCategoriesAsync(cancellationToken, product.CategoryId);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await apiClient.SendAsync(HttpMethod.Put, $"Products/mine/{model.ProductId}", cancellationToken, model);
                if (result.IsSuccess)
                {
                    TempData["ProductMessage"] = "Property updated successfully.";
                    return RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" });
                }

                if (result.StatusCode == HttpStatusCode.Unauthorized) return Unauthorized();
                if (result.StatusCode == HttpStatusCode.Forbidden) return Forbid();
                if (result.StatusCode == HttpStatusCode.NotFound) return NotFound();

                result.AddErrorsTo(ModelState);
            }

            await LoadCategoriesAsync(cancellationToken, model.CategoryId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int productId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"Products/mine/{productId}", cancellationToken);
            if (result.IsSuccess)
            {
                TempData["ProductMessage"] = "Property deleted successfully.";
            }
            else if (result.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Unauthorized();
            }
            else if (result.StatusCode == HttpStatusCode.Forbidden)
            {
                return Forbid();
            }
            else
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" });
        }

        private async Task LoadCategoriesAsync(CancellationToken cancellationToken, int selectedCategoryId = 0)
        {
            var result = await apiClient.GetResultAsync<List<ResultCategoryDto>>("Categories", cancellationToken);
            var options = result.Value?
                .Where(category => category.CategoryStatus || category.CategoryId == selectedCategoryId)
                .Select(category => new SelectListItem
                {
                    Text = category.CategoryName,
                    Value = category.CategoryId.ToString()
                })
                .ToList() ?? [];

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, $"Unable to load categories. {result.ErrorMessage}");
                if (selectedCategoryId > 0)
                {
                    options.Add(new SelectListItem($"Category #{selectedCategoryId}", selectedCategoryId.ToString()));
                }
            }

            ViewBag.categories = options;
        }
    }
}
