using HomeScope_Dapper_Api.DTOs.PopularLocationDTOs;

namespace HomeScope_Dapper_Api.Repositories.PopularLocationRepository
{
    public interface IPopularLocationRepository
    {
        Task<List<ResultPopularLocationDto>> GetAllPopularLocationsAsync();
        Task CreatePopularLocation(CreatePopularLocationDto popularLocationDto);

        Task DeletePopularLocation(int popularLocationId);
        Task UpdatePopularLocation(int popularLocationId, UpdatePopularLocationDto updatePopularLocationDto);
        Task<GetPopularLocationDto?> GetPopularLocationByIdAsync(int popularLocationId);
    }
}
