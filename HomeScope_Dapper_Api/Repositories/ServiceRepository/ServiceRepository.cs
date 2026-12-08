using Dapper;
using HomeScope_Dapper_Api.DTOs.ServiceDTOs;
using HomeScope_Dapper_Api.DTOs.WhoWeAreDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.ServiceRepository
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly Context _context;
        public ServiceRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateService(CreateServiceDto serviceDto)
        {
            string query = "insert into Service (ServiceName, ServiceStatus) values (@ServiceName, @ServiceStatus)";
            var parameters = new DynamicParameters();
            parameters.Add("@ServiceName", serviceDto.ServiceName);
            parameters.Add("@ServiceStatus", serviceDto.ServiceStatus);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteService(int serviceId)
        {
            string query = "DELETE FROM Service WHERE ServiceID = @serviceId";
            var parameters = new DynamicParameters();
            parameters.Add("@ServiceID", serviceId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultServiceDto>> GetAllServicesAsync()
        {
            string query = "SELECT * FROM Service";
            using (var connection = _context.CreateConnection())
            {
                var services = await connection.QueryAsync<ResultServiceDto>(query);
                return services.ToList();
            }
        }

        public async Task<GetServiceDto?> GetServiceByIdAsync(int serviceId)
        {
            string query = "SELECT * FROM Service WHERE ServiceID = @serviceId";
            var parameters = new DynamicParameters();
            parameters.Add("@serviceId", serviceId);
            using (var connection = _context.CreateConnection())
            {
                var service = await connection.QueryFirstOrDefaultAsync<GetServiceDto>(query, parameters);
                return service;
            }
        }

        public async Task UpdateService(int serviceId, UpdateServiceDto updateServiceDto)
        {
            string query = "UPDATE Service SET ServiceName = @ServiceName, ServiceStatus = @ServiceStatus WHERE ServiceID = @ServiceID";
            var parameters = new DynamicParameters();
            parameters.Add("@ServiceID", serviceId);
            parameters.Add("@ServiceName", updateServiceDto.ServiceName);
            parameters.Add("@ServiceStatus", updateServiceDto.ServiceStatus);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
