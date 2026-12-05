using HomeScope_Dapper_UI.DTOs.ServiceDTOs;
using HomeScope_Dapper_UI.DTOs.WhoWeAreDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultWhoWeAreComponentPartial : ViewComponent
    {

        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultWhoWeAreComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var client2 = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:44311/api/WhoWeAre");
            var response2 = await client.GetAsync("https://localhost:44311/api/Service");
            if (response.IsSuccessStatusCode && response2.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var jsonData2 = await response2.Content.ReadAsStringAsync();
                var whoWeAre = JsonSerializer.Deserialize<List<ResultWhoWeAreDto>>(jsonData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                var services = JsonSerializer.Deserialize<List<ResultServiceDto>>(jsonData2, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                ViewBag.title = whoWeAre.Select(x => x.Title).FirstOrDefault();
                ViewBag.subtitle = whoWeAre.Select(x => x.Subtitle).FirstOrDefault();
                ViewBag.description1 = whoWeAre.Select(x => x.Description1).FirstOrDefault();
                ViewBag.description2 = whoWeAre.Select(x => x.Description2).FirstOrDefault();
             
                return View(services);

            }
            return View();
        }
    }
}  
