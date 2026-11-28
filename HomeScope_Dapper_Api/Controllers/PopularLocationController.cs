using HomeScope_Dapper_Api.Repositories.PopularLocationRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PopularLocationController : ControllerBase
    {
        private readonly IPopularLocationRepository _popularLocationRepository;
        public PopularLocationController(IPopularLocationRepository popularLocationRepository)
        {
            _popularLocationRepository = popularLocationRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPopularLocations()
        {
            var popularLocations = await _popularLocationRepository.GetAllPopularLocationsAsync();
            return Ok(popularLocations);
        }
    }
}
