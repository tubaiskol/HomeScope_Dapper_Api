using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatisticsController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var summary = await apiClient.GetResultAsync<ResultDashboardStatisticsDto>("Statistics/summary", cancellationToken);
            if (summary.Value is not { } statistics)
            {
                return View("AdminRequestError", summary.ErrorMessage);
            }

            var categories = await apiClient.GetResultAsync<List<ResultCategoryStatisticsDto>>(
                "Statistics/product-count-by-category", cancellationToken);
            if (categories.Value is null)
            {
                return View("AdminRequestError", categories.ErrorMessage);
            }

            var listingTypes = await apiClient.GetResultAsync<List<ResultListingTypeStatisticsDto>>(
                "Statistics/product-count-by-type", cancellationToken);
            if (listingTypes.Value is null)
            {
                return View("AdminRequestError", listingTypes.ErrorMessage);
            }

            statistics.CategoryStatistics = categories.Value;
            statistics.ListingTypeStatistics = listingTypes.Value;
            return View(statistics);
        }
    }
}
