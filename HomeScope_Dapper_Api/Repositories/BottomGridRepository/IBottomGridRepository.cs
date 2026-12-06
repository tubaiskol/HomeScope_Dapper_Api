using HomeScope_Dapper_Api.DTOs.BottomGridDTOs;
using HomeScope_Dapper_Api.DTOs.CategoryDTOs;

namespace HomeScope_Dapper_Api.Repositories.BottomGridRepository
{
    public interface IBottomGridRepository
    {
        Task<List<ResultBottomGridDto>> GetAllBottomGridsAsync();
        Task CreateBottomGrid(CreateBottomGridDto bottomGridDto);

        Task DeleteBottomGrid(int bottomGridId);
        Task UpdateBottomGrid(int bottomGridId, UpdateBottomGridDto updateBottomGridDto);
        Task<GetBottomGridDto?> GetBottomGridByIdAsync(int bottomGridId);
    }
}
