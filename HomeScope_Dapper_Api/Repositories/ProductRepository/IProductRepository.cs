using HomeScope_Dapper_Api.DTOs.ProductDTOs;

namespace HomeScope_Dapper_Api.Repositories.ProductRepository
{
    public interface IProductRepository
    {
        Task<List<ResultProductListItemDto>> GetAllProductsAsync();
        Task<List<ResultProductWithCategoryDto?>> GetAllProductsWithCategoryAsync();
        Task<List<ResultProductWithCategoryDto>> GetDealsAsync(CancellationToken cancellationToken);
        Task<ResultProductDto?> GetProductByIdAsync(int productId);
        Task<ResultProductWithCategoryDto?> GetProductWithCategoryByIdAsync(int productId, CancellationToken cancellationToken);
        Task CreateProductAsync(CreateProductDto createProductDto);
        Task<bool?> UpdateProductAsync(int productId, UpdateProductDto updateProductDto);
        Task<bool?> DeleteProductAsync(int productId);
        Task<List<ResultProductAdvertByEmployeeDto>> GetProductsByUserIdAsync(int userId, CancellationToken cancellationToken);
    }
}
