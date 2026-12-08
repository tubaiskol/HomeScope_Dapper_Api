using HomeScope_Dapper_UI.DTOs.ContactDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;
using HomeScope_Dapper_UI.DTOs.TestimonialDTOs;
using HomeScope_Dapper_UI.DTOs.ToDoListDTOs;
using HomeScope_Dapper_UI.Models;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    public class DashboardController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var summaryTask = apiClient.GetAsync<ResultDashboardStatisticsDto>("Statistics/summary", cancellationToken);
            var latestProductsTask = apiClient.GetAsync<List<ResultProductWithCategoryDto>>("Statistics/latest-products", cancellationToken);
            var latestMessagesTask = apiClient.GetAsync<List<ResultContactDto>>("Contact/last-4-contacts", cancellationToken);
            var testimonialsTask = apiClient.GetAsync<List<ResultTestimonialDto>>("Testimonials", cancellationToken);
            var latestToDoListTask = apiClient.GetAsync<List<ResultToDoListDto>>("ToDoList/last-4-contacts", cancellationToken);

            await Task.WhenAll(summaryTask, latestProductsTask, latestMessagesTask, testimonialsTask, latestToDoListTask);

            return View(new DashboardViewModel(
                await summaryTask, await latestProductsTask, await latestMessagesTask, await testimonialsTask, await latestToDoListTask));
        }
    }
}
