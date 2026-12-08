using HomeScope_Dapper_Api.Models.DapperContext;
using HomeScope_Dapper_Api.DTOs.WhoWeAreDTOs;
using Dapper;

namespace HomeScope_Dapper_Api.Repositories.WhoWeAreRepository
{
    public class WhoWeAreRepository : IWhoWeAreRepository
    {
        private readonly Context _context;
        public WhoWeAreRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateWhoWeAre(CreateWhoWeAreDto whoWeAreDto)
        {
            string query = "insert into WhoWeAre (Title, Subtitle, Description1, Description2) values (@Title, @Subtitle, @Description1, @Description2)";
            var parameters = new DynamicParameters();
            parameters.Add("@Title", whoWeAreDto.Title);
            parameters.Add("@Subtitle", whoWeAreDto.Subtitle);
            parameters.Add("@Description1", whoWeAreDto.Description1);
            parameters.Add("@Description2", whoWeAreDto.Description2);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteWhoWeAre(int whoWeAreDetailId)
        {
            string query = "DELETE FROM WhoWeAre WHERE WhoWeAreDetailId = @whoWeAreDetailId";
            var parameters = new DynamicParameters();
            parameters.Add("@WhoWeAreDetailId", whoWeAreDetailId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultWhoWeAreDto>> GetAllWhoWeAreAsync()
        {
            string query = "SELECT * FROM WhoWeAre";
            using (var connection = _context.CreateConnection())
            {
                var whoWeAre = await connection.QueryAsync<ResultWhoWeAreDto>(query);
                return whoWeAre.ToList();
            }
        }

        public async Task<GetWhoWeAreDto?> GetWhoWeAreByIdAsync(int whoWeAreDetailId)
        {
            string query = "SELECT * FROM WhoWeAre WHERE WhoWeAreDetailId = @whoWeAreDetailId";
            var parameters = new DynamicParameters();
            parameters.Add("@whoWeAreDetailId", whoWeAreDetailId);
            using (var connection = _context.CreateConnection())
            {
                var whoWeAre = await connection.QueryFirstOrDefaultAsync<GetWhoWeAreDto>(query, parameters);
                return whoWeAre;
            }
        }

        public async Task UpdateWhoWeAre(int whoWeAreId, UpdateWhoWeAreDto updateWhoWeAreDto)
        {
            string query = "UPDATE WhoWeAre SET Title = @Title, Subtitle = @subtitle, Description1 = @description1, Description2 = @description2 WHERE WhoWeAreDetailId = @whoWeAreDetailId";
            var parameters = new DynamicParameters();
            parameters.Add("@whoWeAreDetailId", whoWeAreId);
            parameters.Add("@Title", updateWhoWeAreDto.Title);
            parameters.Add("@Subtitle", updateWhoWeAreDto.Subtitle);
            parameters.Add("@Description1", updateWhoWeAreDto.Description1);
            parameters.Add("@Description2", updateWhoWeAreDto.Description2);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
