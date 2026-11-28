using HomeScope_Dapper_Api.DTOs.ServiceDTOs;

namespace HomeScope_Dapper_Api.Repositories.ServiceRepository
{
    public interface IServiceRepository
    {
        Task<List<ResultServiceDto>> GetAllServicesAsync();
        void CreateService(CreateServiceDto serviceDto);

        void DeleteService(int serviceId);
        void UpdateService(int serviceId, UpdateServiceDto updateServiceDto);
        Task<GetServiceDto?> GetServiceByIdAsync(int serviceId);
    }
}
