using Dapper;
using HomeScope_Dapper_Api.DTOs.BottomGridDTOs;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.BottomGridRepository
{
    public class BottomGridRepository : IBottomGridRepository
    {
        private readonly Context _context;
        public BottomGridRepository(Context context)
        {
            _context = context;
        }
        public async Task CreateBottomGrid(CreateBottomGridDto bottomGridDto)
        {
            string query = "insert into BottomGrid (Icon, Title, Description, ButtonText, ButtonUrl) values (@icon, @title, @description, @buttonText, @buttonUrl)";
            var parameters = new DynamicParameters();
            parameters.Add(@"icon", bottomGridDto.Icon);
            parameters.Add(@"title", bottomGridDto.Title);
            parameters.Add(@"description", bottomGridDto.Description);
            parameters.Add(@"buttonText", bottomGridDto.ButtonText);
            parameters.Add(@"buttonUrl", bottomGridDto.ButtonUrl);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteBottomGrid(int bottomGridId)
        {
            string query = "DELETE FROM BottomGrid WHERE BottomGridID = @bottomGridId";
            var parameter = new DynamicParameters();
            parameter.Add("@bottomGridId", bottomGridId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameter);
            }
        }

        public async Task<List<ResultBottomGridDto>> GetAllBottomGridsAsync()
        {
            string query = "SELECT * FROM BottomGrid";
            var parameters = new DynamicParameters();

            using (var connection = _context.CreateConnection())
            {
                var bottomgrids = await connection.QueryAsync<ResultBottomGridDto?>(query, parameters);
                return bottomgrids.ToList();
            }
            
        }

        public async Task<GetBottomGridDto?> GetBottomGridByIdAsync(int bottomGridId)
        {
            string query = "SELECT * FROM BottomGrid WHERE BottomGridID = @bottomGridId";
            var parameter = new DynamicParameters();
            parameter.Add(@"bottomGridId", bottomGridId);
            using (var connection = _context.CreateConnection())
            {
                var bottomgrid = await connection.QueryFirstOrDefaultAsync<GetBottomGridDto>(query, parameter);
                return bottomgrid;
            }
        }

        public async Task UpdateBottomGrid(int bottomGridId, UpdateBottomGridDto updateBottomGridDto)
        {
            string query = "UPDATE BottomGrid SET Description=@description, ButtonText=@buttonText, ButtonUrl=@buttonUrl WHERE BottomGridID=@bottomGridId";
            var parameters = new DynamicParameters();
            parameters.Add("@bottomGridId", bottomGridId);
            parameters.Add("@description", updateBottomGridDto.Description);
            parameters.Add("@buttonText", updateBottomGridDto.ButtonText);
            parameters.Add("@buttonUrl", updateBottomGridDto.ButtonUrl);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
