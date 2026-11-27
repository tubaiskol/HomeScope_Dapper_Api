using HomeScope_Dapper_Api.DTOs.WhoWeAreDTOs;

namespace HomeScope_Dapper_Api.Repositories.WhoWeAreRepository
{
    public interface IWhoWeAreRepository
    {
        Task<List<ResultWhoWeAreDto>> GetAllWhoWeAreAsync();
        void CreateWhoWeAre(CreateWhoWeAreDto whoWeAreDto);

        void DeleteWhoWeAre(int whoWeAreId);
        void UpdateWhoWeAre(int whoWeAreId, UpdateWhoWeAreDto updateWhoWeAreDto);
        Task<GetWhoWeAreDto?> GetWhoWeAreByIdAsync(int whoWeAreId);
    }
}
