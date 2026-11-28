using Dapper;
using HomeScope_Dapper_Api.DTOs.BottomGridDTOs;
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
        public void CreateBottomGrid(CreateBottomGridDto bottomGridDto)
        {
            throw new NotImplementedException();
        }

        public void DeleteBottomGrid(int bottomGridId)
        {
            throw new NotImplementedException();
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

        public Task<GetBottomGridDto?> GetBottomGridByIdAsync(int bottomGridId)
        {
            throw new NotImplementedException();
        }

        public void UpdateBottomGrid(int bottomGridId, UpdateBottomGridDto updateBottomGridDto)
        {
            throw new NotImplementedException();
        }
    }
}
