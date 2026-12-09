using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    public class MyAdvertsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public MyAdvertsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int employeeId)
        {
            employeeId = 1; // Replace with the actual employee ID you want to use
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:44311/api/Products/by-employee/{employeeId}");
            if (response.IsSuccessStatusCode)
            {
                var jsondata = await response.Content.ReadAsStringAsync();
                var adverts = await response.Content.ReadFromJsonAsync<List<ResultProductAdvertByEmployeeDto>>();
                return View(adverts);
            }
                return View();
        }

        public IActionResult Inactive()
        {
            return View();
        }
    }
}
