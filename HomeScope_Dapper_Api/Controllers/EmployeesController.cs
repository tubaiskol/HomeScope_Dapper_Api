using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.Repositories.EmployeeRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeesController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto employeeDto)
        {
            await _employeeRepository.CreateEmployee(employeeDto);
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
        public async Task<IActionResult> UpdateEmployee(int employeeId, UpdateEmployeeDto updateEmployeeDto)
        {
            await _employeeRepository.UpdateEmployee(employeeId, updateEmployeeDto);
            return NoContent();

        }

        [HttpGet("{employeeId:int}")]
        public async Task<IActionResult> GetEmployeeById(int employeeId)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId);
            return employee is null ? NotFound() : Ok(employee);
        }
    }
}
