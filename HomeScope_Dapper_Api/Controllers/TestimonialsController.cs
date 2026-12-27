using HomeScope_Dapper_Api.Repositories.TestimonialRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialsController(ITestimonialRepository testimonialRepository) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllTestimonials()
        {
            var testimonials = await testimonialRepository.GetAllTestimonialsAsync();
            return Ok(testimonials);
        }
    }
}
