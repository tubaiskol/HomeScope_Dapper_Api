using HomeScope_Dapper_Api.DTOs.ProductDTOs;

namespace HomeScope_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task<List<ResultProductListItemDto>> GetAllProductsAsync();
        Task<List<ResultProductWithCategoryDto?>> GetAllProductsWithCategoryAsync();
        Task<ResultProductDto?> GetProductByIdAsync(int productId);
        Task CreateProductAsync(CreateProductDto createProductDto);
        Task<bool> UpdateProductAsync(int productId, UpdateProductDto updateProductDto);
        Task<bool> DeleteProductAsync(int productId);
    }
}
