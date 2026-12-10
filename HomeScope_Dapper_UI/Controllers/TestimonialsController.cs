using HomeScope_Dapper_UI.DTOs.TestimonialDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TestimonialsController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var testimonials = await apiClient.GetAsync<List<ResultTestimonialDto>>("Testimonials", cancellationToken);
            return View(testimonials);
        }
    }
}
