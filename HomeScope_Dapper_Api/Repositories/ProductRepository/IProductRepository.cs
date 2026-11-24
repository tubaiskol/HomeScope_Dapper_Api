using HomeScope_Dapper_Api.DTOs.ProductDTOs;

namespace HomeScope_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task<List<ResultProductDto?>> GetAllProductsAsync();
        Task<List<ResultProductWithCategoryDto?>> GetAllProductsWithCategoryAsync();
        Task<ResultProductDto?> GetProductByIdAsync(int productId);
    }
}
