using HomeScope_Dapper_Api.DTOs.CategoryDTOs;

namespace HomeScope_Dapper_Api.Repositories.CategoryRepository

{
    public interface ICategoryRepository
    {
        Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
        void CreateCategory(CreateCategoryDto categoryDto);

        void DeleteCategory(int categoryId);
        void UpdateCategory(int categoryId, UpdateCategoryDto updateCategoryDto);
        Task<GetCategoryDto?> GetCategoryByIdAsync(int categoryId);

    }
}
