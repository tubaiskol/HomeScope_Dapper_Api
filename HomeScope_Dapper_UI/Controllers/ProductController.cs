using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace HomeScope_Dapper_UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync("https://localhost:44311/api/Products/with-category");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var products = JsonSerializer.Deserialize<List<ResultProductDto>>(jsonData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return View(products);

            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            await LoadCategoriesAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var json = JsonSerializer.Serialize(createProductDto);
            StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("https://localhost:44311/api/Products", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, $"The property could not be created. The API returned {(int)response.StatusCode} ({response.ReasonPhrase}).");
            await LoadCategoriesAsync();
            return View(createProductDto);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int productId, string? returnTo)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync($"https://localhost:44311/api/Products/{productId}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            response.EnsureSuccessStatusCode();
            var jsonData = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<ResultProductDto>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new InvalidOperationException("The products API returned an empty response.");

            var updateProductDto = new UpdateProductDto
            {
                productID = product.productID,
                categoryId = product.categoryId,
                title = product.title,
                price = product.price,
                city = product.city,
                district = product.district,
                coverImage = product.coverImage,
                address = product.address,
                type = product.type,
                dealOfTheDay = product.dealOfTheDay
            };

            await LoadCategoriesAsync();
            ViewBag.ReturnTo = Url.IsLocalUrl(returnTo) ? returnTo : Url.Action(nameof(Index));
            return View(updateProductDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto, string? returnTo)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var json = JsonSerializer.Serialize(updateProductDto);
            using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PutAsync($"https://localhost:44311/api/Products/{updateProductDto.productID}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["ProductMessage"] = "Property updated successfully.";
                return Url.IsLocalUrl(returnTo) ? LocalRedirect(returnTo!) : RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, $"The property could not be updated. The API returned {(int)response.StatusCode} ({response.ReasonPhrase}).");
            await LoadCategoriesAsync();
            ViewBag.ReturnTo = Url.IsLocalUrl(returnTo) ? returnTo : Url.Action(nameof(Index));
            return View(updateProductDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int productId, string? returnTo)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.DeleteAsync($"https://localhost:44311/api/Products/{productId}");

            if (response.IsSuccessStatusCode)
            {
                TempData["ProductMessage"] = "Property deleted successfully.";
            }
            else
            {
                TempData["ProductMessage"] = $"The property could not be deleted. The API returned {(int)response.StatusCode} ({response.ReasonPhrase}).";
            }

            return Url.IsLocalUrl(returnTo) ? LocalRedirect(returnTo!) : RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync()
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync("https://localhost:44311/api/Categories");
            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();
            var categories = JsonSerializer.Deserialize<List<ResultCategoryDto>>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new InvalidOperationException("The categories API returned an empty response.");

            ViewBag.categories = categories.Select(category => new SelectListItem
            {
                Text = category.CategoryName,
                Value = category.CategoryId.ToString()
            }).ToList();
        }
    }
}
