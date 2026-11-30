using HomeScope_Dapper_Api.DTOs.CategoryDTOs;

namespace HomeScope_Dapper_Api.Repositories.CategoryRepository

{
    public interface ICategoryRepository
    {
        Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
        void CreateCategory(CreateCategoryDto categoryDto);

        Task DeleteCategory(int categoryId);
        Task UpdateCategory(int categoryId, UpdateCategoryDto updateCategoryDto);
        Task<GetCategoryDto?> GetCategoryByIdAsync(int categoryId);

    }
}
