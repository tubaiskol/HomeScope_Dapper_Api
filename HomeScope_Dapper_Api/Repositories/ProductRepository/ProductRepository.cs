using Dapper;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly Context _context;
      
        public ProductRepository(Context context)
        {
            _context = context;
        }
        public async Task<List<ResultProductListItemDto>> GetAllProductsAsync()
        {
            const string query = "SELECT ProductID, Title, Price, City, District, CoverImage, Address, Type, DealOfTheDay FROM Product";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<ResultProductListItemDto>(query);
                return products.ToList();
            }
        }

        public async Task<List<ResultProductWithCategoryDto?>> GetAllProductsWithCategoryAsync()
        {
            string query = "SELECT p.ProductID, p.Title, p.Price, p.Address, p.City, p.District, c.CategoryName, p.Type, p.CoverImage, p.DealOfTheDay, p.AdvertDate FROM Product p INNER JOIN Category c ON p.ProductCategory = c.CategoryID";
            var parameters = new DynamicParameters();
            using (var connection = _context.CreateConnection())
            {
                var productsWithCategory = await connection.QueryAsync<ResultProductWithCategoryDto?>(query, parameters);
                return productsWithCategory.ToList();
            }
        }

        public async Task<ResultProductDto?> GetProductByIdAsync(int productId)
        {
            string query = "SELECT ProductID, ProductCategory AS CategoryId, Title, Price, City, District, CoverImage, Address, Type, DealOfTheDay FROM Product WHERE ProductID = @productId";
            var parameter = new DynamicParameters();
            parameter.Add(@"productId", productId);
            using (var connection = _context.CreateConnection())
            {
                var product = await connection.QueryFirstOrDefaultAsync<ResultProductDto?>(query, parameter);
                return product;
            }
        }

        public async Task CreateProductAsync(CreateProductDto createProductDto)
        {
            const string query = "INSERT INTO Product (Title, Price, City, District, Address, ProductCategory, CoverImage, Type, DealOfTheDay) VALUES (@Title, @Price, @City, @District, @Address, @CategoryId, @CoverImage, @Type, @DealOfTheDay)";
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, createProductDto);
            }
        }

        public async Task<bool> UpdateProductAsync(int productId, UpdateProductDto updateProductDto)
        {
            const string query = "UPDATE Product SET Title = @Title, Price = @Price, City = @City, District = @District, Address = @Address, ProductCategory = @CategoryId, CoverImage = @CoverImage, Type = @Type, DealOfTheDay = @DealOfTheDay WHERE ProductID = @ProductID; SELECT CASE WHEN EXISTS (SELECT 1 FROM Product WHERE ProductID = @ProductID) THEN 1 ELSE 0 END";
            var parameters = new DynamicParameters();
            parameters.Add("Title", updateProductDto.Title);
            parameters.Add("Price", updateProductDto.Price);
            parameters.Add("City", updateProductDto.City);
            parameters.Add("District", updateProductDto.District);
            parameters.Add("Address", updateProductDto.Address);
            parameters.Add("CategoryId", updateProductDto.CategoryId);
            parameters.Add("CoverImage", updateProductDto.CoverImage);
            parameters.Add("Type", updateProductDto.Type);
            parameters.Add("DealOfTheDay", updateProductDto.DealOfTheDay);
            parameters.Add(@"productId", productId);
            using (var connection = _context.CreateConnection())
            {
                return await connection.QuerySingleAsync<bool>(query, parameters);
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            const string query = "DELETE FROM Product WHERE ProductID = @productId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { productId }) > 0;
            }
        }
    }
}
