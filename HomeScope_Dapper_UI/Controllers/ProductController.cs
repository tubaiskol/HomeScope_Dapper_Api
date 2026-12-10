using System.Net;
using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class ProductController(AdminApiClient apiClient) : Controller
    {
        private const string ProductListEndpoint = "Products/with-category";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultProductDto>>(ProductListEndpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Rows(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultProductDto>>(ProductListEndpoint, cancellationToken);
            return result.Value is { } products
                ? PartialView("_ProductRows", products)
                : StatusCode(StatusCodes.Status502BadGateway);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct(CancellationToken cancellationToken)
        {
            await LoadCategoriesAsync(cancellationToken);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await apiClient.SendAsync(HttpMethod.Post, "Products", cancellationToken, model);
                if (result.IsSuccess)
                {
                    return RedirectToAction(nameof(Index));
                }

                result.AddErrorsTo(ModelState);
            }

            await LoadCategoriesAsync(cancellationToken, model.CategoryId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int productId, string? returnTo, CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<UpdateProductDto>($"Products/{productId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (result.Value is not { } product)
            {
                return View("AdminRequestError", result.ErrorMessage);
            }

            await LoadCategoriesAsync(cancellationToken, product.CategoryId);
            ViewBag.ReturnTo = Url.IsLocalUrl(returnTo) ? returnTo : Url.Action(nameof(Index));
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto model, string? returnTo, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await apiClient.SendAsync(HttpMethod.Put, $"Products/{model.ProductId}", cancellationToken, model);
                if (result.IsSuccess)
                {
                    TempData["ProductMessage"] = "Property updated successfully.";
                    return Url.IsLocalUrl(returnTo) ? LocalRedirect(returnTo!) : RedirectToAction(nameof(Index));
                }

                if (result.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                result.AddErrorsTo(ModelState);
            }

            await LoadCategoriesAsync(cancellationToken, model.CategoryId);
            ViewBag.ReturnTo = Url.IsLocalUrl(returnTo) ? returnTo : Url.Action(nameof(Index));
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int productId, string? returnTo, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"Products/{productId}", cancellationToken);
            if (result.IsSuccess)
            {
                TempData["ProductMessage"] = "Property deleted successfully.";
            }
            else
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return Url.IsLocalUrl(returnTo) ? LocalRedirect(returnTo!) : RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync(CancellationToken cancellationToken, int selectedCategoryId = 0)
        {
            var result = await apiClient.GetResultAsync<List<ResultCategoryDto>>("Categories", cancellationToken);
            var options = result.Value?.Select(category => new SelectListItem
            {
                Text = category.CategoryName,
                Value = category.CategoryId.ToString()
            }).ToList() ?? [];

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
