using HomeScope_Dapper_Api.DTOs.ToDoListDTOs;
using HomeScope_Dapper_Api.Repositories.ToDoListRepository;
using HomeScope_Dapper_Api.Hubs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class ToDoListController(IToDoListRepository toDoListRepository, LiveNotifications notifications) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ResultToDoListDto>>> GetAllToDoLists()
        {
            return Ok(await toDoListRepository.GetAllToDoListsAsync());
        }

        [HttpGet("last-4-contacts")]
        public async Task<ActionResult<List<ResultToDoListDto>>> GetLatestToDoLists()
        {
            return Ok(await toDoListRepository.GetLatestToDoListsAsync());
        }

        [HttpGet("{toDoListId:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GetToDoListDto>> GetToDoListById(int toDoListId)
        {
            var toDoList = await toDoListRepository.GetToDoListByIdAsync(toDoListId);
            return toDoList is null ? NotFound() : Ok(toDoList);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateToDoList(CreateToDoListDto toDoListDto)
        {
            toDoListDto.Description = toDoListDto.Description.Trim();
            await toDoListRepository.CreateToDoList(toDoListDto);
            await notifications.TasksChangedAsync();
            return Ok("To-Do list created successfully.");
        }

        [HttpPatch("{toDoListId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateToDoList(int toDoListId, UpdateToDoListDto updateToDoListDto)
        {
            updateToDoListDto.Description = updateToDoListDto.Description?.Trim();
            if (updateToDoListDto.Description == string.Empty)
            {
                ModelState.AddModelError(nameof(UpdateToDoListDto.Description), "Enter a task description.");
                return ValidationProblem(ModelState);
            }

            if (updateToDoListDto.Description is null && updateToDoListDto.Status is null)
            {
                return BadRequest("Provide a description or status to update.");
            }

            var updated = await toDoListRepository.UpdateToDoList(toDoListId, updateToDoListDto);
            if (!updated)
            {
                return NotFound();
            }

            await notifications.TasksChangedAsync();
            return NoContent();
        }

        [HttpDelete("{toDoListId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteToDoList(int toDoListId)
        {
            var deleted = await toDoListRepository.DeleteToDoList(toDoListId);
            if (!deleted)
            {
                return NotFound();
            }

            await notifications.TasksChangedAsync();
            return NoContent();
        }
    }
}
