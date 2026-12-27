using HomeScope_Dapper_UI.DTOs.TestimonialDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultOurTestimonialComponentPartial(AdminApiClient apiClient) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var testimonials = await apiClient.GetAsync<List<ResultTestimonialDto>>("Testimonials", HttpContext.RequestAborted);
            return View(testimonials);
        }
    }
}
