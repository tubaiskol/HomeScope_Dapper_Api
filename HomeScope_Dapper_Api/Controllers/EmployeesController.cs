using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.Repositories.EmployeeRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using HomeScope_Dapper_Api.Repositories.UserRepository;
using Microsoft.Data.SqlClient;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IUserRepository _users;
        public EmployeesController(IEmployeeRepository employeeRepository, IUserRepository users)
        {
            _employeeRepository = employeeRepository;
            _users = users;
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto employeeDto, CancellationToken cancellationToken)
        {
            if (!await ValidateAccountAsync(employeeDto.UserId, cancellationToken)) return ValidationProblem();
            try { await _employeeRepository.CreateEmployee(employeeDto); }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            { return Conflict(new { message = "This agent account is already linked to another employee." }); }
            return Ok("Employee created successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{employeeId:int}")]
        public async Task<IActionResult> DeleteEmployee(int employeeId)
        {
            await _employeeRepository.DeleteEmployee(employeeId);
            return Ok("Employee deleted successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{employeeId:int}")]
        public async Task<IActionResult> UpdateEmployee(int employeeId, UpdateEmployeeDto updateEmployeeDto, CancellationToken cancellationToken)
        {
            if (!await ValidateAccountAsync(updateEmployeeDto.UserId, cancellationToken)) return ValidationProblem();
            try { await _employeeRepository.UpdateEmployee(employeeId, updateEmployeeDto); }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            { return Conflict(new { message = "This agent account is already linked to another employee." }); }
            return NoContent();

        }

        [Authorize(Roles = "Admin")]
        [HttpGet("agent-accounts")]
        public async Task<IActionResult> GetAgentAccounts(CancellationToken cancellationToken)
            => Ok(await _users.GetAgentAccountsAsync(cancellationToken));

        private async Task<bool> ValidateAccountAsync(int? userId, CancellationToken cancellationToken)
        {
            if (userId is null) return true;
            if ((await _users.GetProfileAsync(userId.Value, cancellationToken))?.Role == "Agent") return true;
            ModelState.AddModelError("UserId", "Select an account with the Agent role.");
            return false;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{employeeId:int}")]
        public async Task<IActionResult> GetEmployeeById(int employeeId)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId);
            return employee is null ? NotFound() : Ok(employee);
        }
    }
}
