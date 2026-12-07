using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;
using HomeScope_Dapper_UI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HomeScope_Dapper_UI.Controllers
{
    public class DashboardController(
        IHttpClientFactory httpClientFactory,
        ILogger<DashboardController> logger) : Controller
    {
        private const string StatisticsApiUrl = "https://localhost:44311/api/Statistics/";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var client = httpClientFactory.CreateClient();
            var summaryTask = GetDashboardDataAsync<ResultDashboardStatisticsDto>(client, "summary", cancellationToken);
            var latestProductsTask = GetDashboardDataAsync<List<ResultProductWithCategoryDto>>(
                client, "latest-products", cancellationToken);

            await Task.WhenAll(summaryTask, latestProductsTask);
            return View(new DashboardViewModel(await summaryTask, await latestProductsTask));
        }

        private async Task<T?> GetDashboardDataAsync<T>(
            HttpClient client, string endpoint, CancellationToken cancellationToken) where T : class
        {
            try
            {
                return await client.GetFromJsonAsync<T>(StatisticsApiUrl + endpoint, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException ||
                (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(exception, "Could not load admin dashboard data from {Endpoint}.", endpoint);
                return null;
            }
        }
    }
}
