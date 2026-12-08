using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultDiscountDayComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultDiscountDayComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync("https://localhost:44311/api/Products/with-category");
            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<ResultProductDto>>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new InvalidOperationException("The products API returned an empty response.");

            return View(products.Where(product => product.DealOfTheDay).ToList());
        }
    }
}
