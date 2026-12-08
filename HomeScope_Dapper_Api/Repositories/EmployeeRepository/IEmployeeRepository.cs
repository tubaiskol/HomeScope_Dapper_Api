using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;

namespace HomeScope_Dapper_Api.Repositories.EmployeeRepository
{
    public interface IEmployeeRepository
    {
        Task<List<ResultEmployeeDto>> GetAllEmployeesAsync();
        Task CreateEmployee(CreateEmployeeDto employeeDto);

        Task DeleteEmployee(int employeeId);
        Task UpdateEmployee(int employeeId, UpdateEmployeeDto updateEmployeeDto);
        Task<GetEmployeeDto?> GetEmployeeByIdAsync(int employeeId);
    }
}
