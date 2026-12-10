using HomeScope_Dapper_Api.DTOs.WhoWeAreDTOs;
using HomeScope_Dapper_Api.Repositories.WhoWeAreRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WhoWeAreController : ControllerBase
    {
        private readonly IWhoWeAreRepository _whoWeAreRepository;
        public WhoWeAreController(IWhoWeAreRepository whoWeAreRepository)
        {
            _whoWeAreRepository = whoWeAreRepository;
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllWhoWeAre()
        {
            var whoWeAre = await _whoWeAreRepository.GetAllWhoWeAreAsync();
            return Ok(whoWeAre);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateWhoWeAre(CreateWhoWeAreDto whoWeAreDto)
        {
            await _whoWeAreRepository.CreateWhoWeAre(whoWeAreDto);
            return Ok("WhoWeAre created successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{whoWeAreDetailId:int}")]
        public async Task<IActionResult> DeleteWhoWeAreById(int whoWeAreDetailId)
        {
            await _whoWeAreRepository.DeleteWhoWeAre(whoWeAreDetailId);
            return Ok("WhoWeAre deleted successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{whoWeAreDetailId:int}")]
        public async Task<IActionResult> UpdateWhoWeAre(int whoWeAreDetailId, UpdateWhoWeAreDto updateWhoWeAreDto)
        {
            await _whoWeAreRepository.UpdateWhoWeAre(whoWeAreDetailId, updateWhoWeAreDto);
            return Ok("WhoWeAre updated successfully.");
        }

        [AllowAnonymous]
        [HttpGet("{whoWeAreDetailId:int}")]
        public async Task<IActionResult> GetWhoWeAreById(int whoWeAreDetailId)
        {
            var whoWeAre = await _whoWeAreRepository.GetWhoWeAreByIdAsync(whoWeAreDetailId);
            return whoWeAre is null ? NotFound() : Ok(whoWeAre);
        }
    }
}
