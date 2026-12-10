using HomeScope_Dapper_UI.DTOs.ContactDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;
using HomeScope_Dapper_UI.DTOs.TestimonialDTOs;
using HomeScope_Dapper_UI.DTOs.ToDoListDTOs;
using HomeScope_Dapper_UI.Models;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var listingsTask = LoadListingsAsync(cancellationToken);
            var latestMessagesTask = LoadMessagesAsync(cancellationToken);
            var testimonialsTask = apiClient.GetAsync<List<ResultTestimonialDto>>("Testimonials", cancellationToken);
            var latestToDoListTask = apiClient.GetAsync<List<ResultToDoListDto>>("ToDoList/last-4-contacts", cancellationToken);

            await Task.WhenAll(listingsTask, latestMessagesTask, testimonialsTask, latestToDoListTask);

            return View(new DashboardViewModel(
                await listingsTask, await latestMessagesTask, await testimonialsTask, await latestToDoListTask));
        }

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Listings(CancellationToken cancellationToken)
        {
            var listings = await LoadListingsAsync(cancellationToken);
            return listings.Summary is not null && listings.LatestProducts is not null
                ? PartialView("_DashboardListings", listings)
                : StatusCode(StatusCodes.Status502BadGateway);
        }

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Messages(CancellationToken cancellationToken)
        {
            var messages = await LoadMessagesAsync(cancellationToken);
            return messages is not null
                ? PartialView("_DashboardMessages", messages)
                : StatusCode(StatusCodes.Status502BadGateway);
        }

        private async Task<DashboardListingsViewModel> LoadListingsAsync(CancellationToken cancellationToken)
        {
            var summary = apiClient.GetAsync<ResultDashboardStatisticsDto>("Statistics/summary", cancellationToken);
            var latestProducts = apiClient.GetAsync<List<ResultProductWithCategoryDto>>("Statistics/latest-products", cancellationToken);
            await Task.WhenAll(summary, latestProducts);
            return new(await summary, await latestProducts);
        }

        private Task<List<ResultContactDto>?> LoadMessagesAsync(CancellationToken cancellationToken)
            => apiClient.GetAsync<List<ResultContactDto>>("Contact/last-4-contacts", cancellationToken);
    }
}
