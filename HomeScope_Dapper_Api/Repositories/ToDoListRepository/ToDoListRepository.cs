using Dapper;
using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.ToDoListDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.ToDoListRepository
{
    public class ToDoListRepository : IToDoListRepository
    {
        private readonly Context _context;
        public ToDoListRepository(Context context)
        {
            _context = context;
        }
        public async Task CreateToDoList(CreateToDoListDto createToDoListDto)
        {

            string query = "insert into ToDoList (Description, Status) values (@Description, @Status)";
            var parameters = new DynamicParameters();
            parameters.Add(@"Description", createToDoListDto.Description);
            parameters.Add(@"Status", createToDoListDto.Status);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<bool> DeleteToDoList(int toDoListId)
        {
            string query = "DELETE FROM ToDoList WHERE ToDoListID = @toDoListId";
            var parameter = new DynamicParameters();
            parameter.Add("@toDoListId", toDoListId);
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameter) > 0;
            }
        }

        public async Task<List<ResultToDoListDto>> GetAllToDoListsAsync()
        {
            string query = "SELECT * FROM ToDoList";
            using (var connection = _context.CreateConnection())
            {
                var toDoList = await connection.QueryAsync<ResultToDoListDto>(query);
                return toDoList.ToList();
            }
        }

        public async Task<List<ResultToDoListDto>> GetLatestToDoListsAsync()
        {
            string query = "SELECT TOP (4) ToDoListID, Description, Status FROM ToDoList ORDER BY ToDoListID DESC";
            using (var connection = _context.CreateConnection())
            {
                var toDoList = await connection.QueryAsync<ResultToDoListDto>(query);
                return toDoList.ToList();
            }
        }

        public async Task<GetToDoListDto?> GetToDoListByIdAsync(int toDoListId)
        {
            string query = "SELECT * FROM ToDoList WHERE ToDoListID = @toDoListId";
            var parameter = new DynamicParameters();
            parameter.Add(@"toDoListId", toDoListId);
            using (var connection = _context.CreateConnection())
            {
                var toDoList = await connection.QueryFirstOrDefaultAsync<GetToDoListDto>(query, parameter);
                return toDoList;
            }
        }

        public async Task<bool> UpdateToDoList(int toDoListId, UpdateToDoListDto updateToDoListDto)
        {
            const string query = """
                UPDATE ToDoList
                SET Description = COALESCE(@Description, Description),
                    Status = COALESCE(@Status, Status)
                WHERE ToDoListID = @toDoListId
                """;
            using (var connection = _context.CreateConnection())
            {
                var parameters = new { toDoListId, updateToDoListDto.Description, updateToDoListDto.Status };
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
