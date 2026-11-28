using HomeScope_Dapper_Api.DTOs.BottomGridDTOs;
using HomeScope_Dapper_Api.DTOs.CategoryDTOs;

namespace HomeScope_Dapper_Api.Repositories.BottomGridRepository
{
    public interface IBottomGridRepository
    {
        Task<List<ResultBottomGridDto>> GetAllBottomGridsAsync();
        void CreateBottomGrid(CreateBottomGridDto bottomGridDto);

        void DeleteBottomGrid(int bottomGridId);
        void UpdateBottomGrid(int bottomGridId, UpdateBottomGridDto updateBottomGridDto);
        Task<GetBottomGridDto?> GetBottomGridByIdAsync(int bottomGridId);
    }
}
