using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.DTOs.PopularLocationDTOs;
using HomeScope_Dapper_Api.Repositories.PopularLocationRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllPopularLocations()
        {
            var popularLocations = await _popularLocationRepository.GetAllPopularLocationsAsync();
            return Ok(popularLocations);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreatePopularLocation(CreatePopularLocationDto popularLocationDto)
        {
            await _popularLocationRepository.CreatePopularLocation(popularLocationDto);
            return Ok("Popular location created successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{locationId:int}")]
        public async Task<IActionResult> DeletePopularLocation(int locationId)
        {
             await _popularLocationRepository.DeletePopularLocation(locationId);
            return Ok("Popular location deleted successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{locationId:int}")]
        public async Task<IActionResult> UpdatePopularLocation(int locationId, UpdatePopularLocationDto updatePopularLocationDto)
        {
            await _popularLocationRepository.UpdatePopularLocation(locationId, updatePopularLocationDto);
            return NoContent();

        }
        [AllowAnonymous]
        [HttpGet("{locationId:int}")]
        public async Task<IActionResult> GetPopularLocationById(int locationId)
        {
            var popularLocation = await _popularLocationRepository.GetPopularLocationByIdAsync(locationId);
            return popularLocation is null ? NotFound() : Ok(popularLocation);
        }
    }
}
