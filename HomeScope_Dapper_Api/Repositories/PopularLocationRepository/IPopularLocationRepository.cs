using HomeScope_Dapper_Api.DTOs.PopularLocationDTOs;

namespace HomeScope_Dapper_Api.Repositories.PopularLocationRepository
{
    public interface IPopularLocationRepository
    {
        Task<List<ResultPopularLocationDto>> GetAllPopularLocationsAsync();
        void CreatePopularLocation(CreatePopularLocationDto popularLocationDto);

        void DeletePopularLocation(int popularLocationId);
        void UpdatePopularLocation(int popularLocationId, UpdatePopularLocationDto updatePopularLocationDto);
        Task<GetPopularLocationDto?> GetPopularLocationByIdAsync(int popularLocationId);
    }
}
