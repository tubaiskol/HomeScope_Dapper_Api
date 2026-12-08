using HomeScope_Dapper_Api.DTOs.WhoWeAreDTOs;

namespace HomeScope_Dapper_Api.Repositories.WhoWeAreRepository
{
    public interface IWhoWeAreRepository
    {
        Task<List<ResultWhoWeAreDto>> GetAllWhoWeAreAsync();
        Task CreateWhoWeAre(CreateWhoWeAreDto whoWeAreDto);

        Task DeleteWhoWeAre(int whoWeAreId);
        Task UpdateWhoWeAre(int whoWeAreId, UpdateWhoWeAreDto updateWhoWeAreDto);
        Task<GetWhoWeAreDto?> GetWhoWeAreByIdAsync(int whoWeAreId);
    }
}
