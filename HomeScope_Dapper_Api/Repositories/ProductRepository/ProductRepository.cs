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
        public async Task<List<ResultProductDto?>> GetAllProductsAsync()
        {
            string query = "SELECT * FROM Product";
            var parameters = new DynamicParameters();

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<ResultProductDto?>(query, parameters);
                return products.ToList();
            }
        }

        public async Task<List<ResultProductWithCategoryDto?>> GetAllProductsWithCategoryAsync()
        {
            string query = "SELECT p.ProductID, p.Title, p.Price,p.Address, p.City, p.District, c.CategoryName, p.Type, p.CoverImage  FROM Product p INNER JOIN Category c ON p.ProductCategory = c.CategoryID";
            var parameters = new DynamicParameters();
            using (var connection = _context.CreateConnection())
            {
                var productsWithCategory = await connection.QueryAsync<ResultProductWithCategoryDto?>(query, parameters);
                return productsWithCategory.ToList();
            }
        }

        public async Task<ResultProductDto?> GetProductByIdAsync(int productId)
        {
            string query = "SELECT * FROM Product WHERE ProductID = @productId";
            var parameter = new DynamicParameters();
            parameter.Add(@"productId", productId);
            using (var connection = _context.CreateConnection())
            {
                var product = await connection.QueryFirstOrDefaultAsync<ResultProductDto?>(query, parameter);
                return product;
            }
        }
    }
}
