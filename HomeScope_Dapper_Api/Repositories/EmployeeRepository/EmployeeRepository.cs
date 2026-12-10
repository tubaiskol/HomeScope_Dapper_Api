using Dapper;
using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.EmployeeRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly Context _context;
        public EmployeeRepository(Context context)
        {
            _context = context;
        }
 
        public async Task CreateEmployee(CreateEmployeeDto employeeDto)
        {
            string query = "INSERT INTO Employee (Name, Title, Mail, PhoneNumber, ImageUrl, Status, UserID) VALUES (@name, @title, @mail, @phoneNumber, @imageUrl, @status, @userId)";
            var parameters = new DynamicParameters();
            parameters.Add(@"name", employeeDto.Name);
            parameters.Add(@"title", employeeDto.Title);
            parameters.Add(@"mail", employeeDto.Mail);
            parameters.Add(@"phoneNumber", employeeDto.PhoneNumber);
            parameters.Add(@"imageUrl", employeeDto.ImageUrl);
            parameters.Add(@"status", true);
            parameters.Add("userId", employeeDto.UserId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteEmployee(int employeeId)
        {
            string query = "DELETE FROM Employee WHERE EmployeeId = @employeeId";
            var parameter = new DynamicParameters();
            parameter.Add("@employeeId", employeeId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameter);
            }
        }

        public async Task<List<ResultEmployeeDto>> GetAllEmployeesAsync()
        {
            string query = "SELECT * FROM Employee";
            using (var connection = _context.CreateConnection())
            {
                var employees = await connection.QueryAsync<ResultEmployeeDto>(query);
                return employees.ToList();
            }
        }

        public async Task<GetEmployeeDto?> GetEmployeeByIdAsync(int employeeId)
        {
            string query = "SELECT * FROM Employee WHERE EmployeeId = @employeeId";
            var parameter = new DynamicParameters();
            parameter.Add(@"employeeId", employeeId);
            using (var connection = _context.CreateConnection())
            {
                var employee = await connection.QueryFirstOrDefaultAsync<GetEmployeeDto>(query, parameter);
                return employee;
            }
        }

        public async Task UpdateEmployee(int employeeId, UpdateEmployeeDto updateEmployeeDto)
        {
            string query = "UPDATE Employee SET Name=@name, Title=@title, Mail=@mail, PhoneNumber=@phoneNumber, ImageUrl=@imageUrl, Status=@status, UserID=@userId WHERE EmployeeId=@employeeId";
            var parameters = new DynamicParameters();
            parameters.Add("@employeeId", employeeId);
            parameters.Add("@name", updateEmployeeDto.Name);
            parameters.Add("@title", updateEmployeeDto.Title);
            parameters.Add("@mail", updateEmployeeDto.Mail);
            parameters.Add("@phoneNumber", updateEmployeeDto.PhoneNumber);
            parameters.Add("@imageUrl", updateEmployeeDto.ImageUrl);
            parameters.Add("@status", updateEmployeeDto.Status);
            parameters.Add("userId", updateEmployeeDto.UserId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
