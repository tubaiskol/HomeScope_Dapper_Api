using HomeScope_Dapper_Api.Repositories.TestimonialRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialsController : ControllerBase
    {
        private readonly ITestimonialRepository _categoryRepository;
        private readonly ITestimonialRepository _testimonialRepository;
        public TestimonialsController(ITestimonialRepository testimonialRepository)
        {
            _testimonialRepository = testimonialRepository;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllTestimonials()
        {
            var testimonials = await _testimonialRepository.GetAllTestimonialsAsync();
            return Ok(testimonials);
        }
    }
}
