using Dapper;
using HomeScope_Dapper_Api.DTOs.ServiceDTOs;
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

        public void CreateService(CreateServiceDto serviceDto)
        {
            throw new NotImplementedException();
        }

        public void DeleteService(int serviceId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ResultServiceDto>> GetAllServicesAsync()
        {
            string query = "SELECT * FROM Service";
            using (var connection = _context.CreateConnection()){
                var services = await connection.QueryAsync<ResultServiceDto>(query);
                return services.ToList();
            }
        }

        public Task<GetServiceDto?> GetServiceByIdAsync(int serviceId)
        {
            throw new NotImplementedException();
        }

        public void UpdateService(int serviceId, UpdateServiceDto updateServiceDto)
        {
            throw new NotImplementedException();
        }
    }
}
