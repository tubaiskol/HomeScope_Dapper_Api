using HomeScope_Dapper_Api.DTOs.ServiceDTOs;
using HomeScope_Dapper_Api.Repositories.ServiceRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceController(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServicesAsync()
        {
            var services = await _serviceRepository.GetAllServicesAsync();
            return Ok(services);
        }
        [HttpPost]
        public async Task<IActionResult> CreateService(CreateServiceDto createServiceDto)
        {
            await _serviceRepository.CreateService(createServiceDto);
            return Ok("Service created successfully.");
        }

        [HttpDelete("{serviceId:int}")]
        public async Task<IActionResult> DeleteServiceById(int serviceId)
        {
            await _serviceRepository.DeleteService(serviceId);
            return Ok("Service deleted successfully.");
        }

        [HttpPut("{serviceId:int}")]
        public async Task<IActionResult> UpdateService(int serviceId, UpdateServiceDto updateServiceDto)
        {
            await _serviceRepository.UpdateService(serviceId, updateServiceDto);
            return Ok("Service updated successfully.");
        }

        [HttpGet("{serviceId:int}")]
        public async Task<IActionResult> GetServiceById(int serviceId)
        {
            var service = await _serviceRepository.GetServiceByIdAsync(serviceId);
            return service is null ? NotFound() : Ok(service);
        }
    }
}
