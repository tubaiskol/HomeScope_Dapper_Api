using HomeScope_Dapper_Api.DTOs.BottomGridDTOs;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.Repositories.BottomGridRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BottomGridController : ControllerBase
    {
        private readonly IBottomGridRepository _bottomGridRepository;
        public BottomGridController(IBottomGridRepository bottomGridRepository)
        {
            _bottomGridRepository = bottomGridRepository;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllBottomGrids()
        {
            var bottomGrids = await _bottomGridRepository.GetAllBottomGridsAsync();
            return Ok(bottomGrids);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateBottomGrid(CreateBottomGridDto bottomGridDto)
        {
            await _bottomGridRepository.CreateBottomGrid(bottomGridDto);
            return Ok("Bottom grid created successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{bottomGridId:int}")]
        public async Task<IActionResult> DeleteBottomGrid(int bottomGridId)
        {
            await _bottomGridRepository.DeleteBottomGrid(bottomGridId);
            return Ok("Bottom grid deleted successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{bottomGridId:int}")]
        public async Task<IActionResult> UpdateBottomGrid(int bottomGridId, UpdateBottomGridDto updateBottomGridDto)
        {
            await _bottomGridRepository.UpdateBottomGrid(bottomGridId, updateBottomGridDto);
            return NoContent();

        }

        [AllowAnonymous]
        [HttpGet("{bottomGridId:int}")]
        public async Task<IActionResult> GetBottomGridById(int bottomGridId)
        {
            var bottomGrid = await _bottomGridRepository.GetBottomGridByIdAsync(bottomGridId);
            return bottomGrid is null ? NotFound() : Ok(bottomGrid);
        }
    }
}
