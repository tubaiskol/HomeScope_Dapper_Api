using HomeScope_Dapper_Api.DTOs.ServiceDTOs;

namespace HomeScope_Dapper_Api.Repositories.ServiceRepository
{
    public interface IServiceRepository
    {
        Task<List<ResultServiceDto>> GetAllServicesAsync();
        Task CreateService(CreateServiceDto serviceDto);

        Task DeleteService(int serviceId);
        Task UpdateService(int serviceId, UpdateServiceDto updateServiceDto);
        Task<GetServiceDto?> GetServiceByIdAsync(int serviceId);
    }
}
