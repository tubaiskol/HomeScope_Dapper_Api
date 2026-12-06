using Dapper;
using HomeScope_Dapper_Api.DTOs.EmployeeDTOs;
using HomeScope_Dapper_Api.DTOs.PopularLocationDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;
using System.Reflection.Metadata;

namespace HomeScope_Dapper_Api.Repositories.PopularLocationRepository
{
    public class PopularLocationRepository : IPopularLocationRepository
    {
        private readonly Context _context;
        public PopularLocationRepository(Context context)
        {
            _context = context;
        }
        public async Task CreatePopularLocation(CreatePopularLocationDto popularLocationDto)
        {
            string query = "insert into PopularLocation (CityName, ImageUrl) values (@cityName, @imageUrl)";
            var parameters = new DynamicParameters();
            parameters.Add(@"cityName", popularLocationDto.CityName);
            parameters.Add(@"imageUrl", popularLocationDto.ImageUrl);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeletePopularLocation(int locationId)
        {
            string query = "DELETE FROM PopularLocation WHERE LocationID = @locationId";
            var parameters = new DynamicParameters();
            parameters.Add(@"locationId", locationId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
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

        public async Task<GetPopularLocationDto?> GetPopularLocationByIdAsync(int locationId)
        {
            string query = "SELECT * FROM PopularLocation WHERE LocationID = @locationId";
            var parameter = new DynamicParameters();
            parameter.Add(@"locationId", locationId);
            using (var connection = _context.CreateConnection())
            {
                var popularLocation = await connection.QueryFirstOrDefaultAsync<GetPopularLocationDto>(query, parameter);
                return popularLocation;
            }
        }

        public async Task UpdatePopularLocation(int locationId, UpdatePopularLocationDto updatePopularLocationDto)
        {
            string query = "UPDATE PopularLocation SET CityName=@cityName, ImageUrl=@imageUrl WHERE LocationID=@locationId";
            var parameters = new DynamicParameters();
            parameters.Add(@"locationId", locationId);
            parameters.Add("@cityName", updatePopularLocationDto.CityName);
            parameters.Add("@imageUrl", updatePopularLocationDto.ImageUrl);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
