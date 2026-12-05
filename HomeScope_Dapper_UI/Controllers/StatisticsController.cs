using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HomeScope_Dapper_UI.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public StatisticsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            var httpClient = _httpClientFactory.CreateClient();
            //Cart data
            var response = await httpClient.GetFromJsonAsync<ResultDashboardStatisticsDto>("https://localhost:44311/api/Statistics/summary");
            if (response is null)
            {
                throw new InvalidOperationException("Dashboard data could not be retrieved.");
            }

            //category chart data
            response.CategoryStatistics = await httpClient.GetFromJsonAsync<List<ResultCategoryStatisticsDto>>("https://localhost:44311/api/Statistics/product-count-by-category")?? new List<ResultCategoryStatisticsDto>();

            //listing type chart data
            response.ListingTypeStatistics = await httpClient.GetFromJsonAsync<List<ResultListingTypeStatisticsDto>>("https://localhost:44311/api/Statistics/product-count-by-type")?? new List<ResultListingTypeStatisticsDto>();

            // latest 5 products data
            response.LatestProducts = await httpClient.GetFromJsonAsync<List<ResultProductWithCategoryDto>>("https://localhost:44311/api/Statistics/latest-products")?? new List<ResultProductWithCategoryDto>();
            
            return View(response);
        }
    }
}
