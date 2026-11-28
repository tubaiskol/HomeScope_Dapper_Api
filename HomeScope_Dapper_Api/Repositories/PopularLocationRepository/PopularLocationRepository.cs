using Dapper;
using HomeScope_Dapper_Api.DTOs.PopularLocationDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.PopularLocationRepository
{
    public class PopularLocationRepository : IPopularLocationRepository
    {
        private readonly Context _context;
        public PopularLocationRepository(Context context)
        {
            _context = context;
        }
        public void CreatePopularLocation(CreatePopularLocationDto popularLocationDto)
        {
            throw new NotImplementedException();
        }

        public void DeletePopularLocation(int popularLocationId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ResultPopularLocationDto>> GetAllPopularLocationsAsync()
        {
            string query = "SELECT * FROM PopularLocation";
            using(var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<ResultPopularLocationDto>(query);
                return result.ToList();
            }
           
        }

        public Task<GetPopularLocationDto?> GetPopularLocationByIdAsync(int popularLocationId)
        {
            throw new NotImplementedException();
        }

        public void UpdatePopularLocation(int popularLocationId, UpdatePopularLocationDto updatePopularLocationDto)
        {
            throw new NotImplementedException();
        }
    }
}
