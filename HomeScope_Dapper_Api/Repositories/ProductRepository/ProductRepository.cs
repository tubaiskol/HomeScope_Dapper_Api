using Dapper;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private const string ProductColumns = """
            p.ProductID, p.Title, p.Price, p.Address, p.City, p.District,
            c.CategoryName, p.[Type], p.CoverImage, p.DealOfTheDay, p.AdvertDate
            """;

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
            const string query = $"SELECT {ProductColumns} FROM Product p INNER JOIN Category c ON p.ProductCategory = c.CategoryID";
            using (var connection = _context.CreateConnection())
            {
                var productsWithCategory = await connection.QueryAsync<ResultProductWithCategoryDto?>(query);
                return productsWithCategory.ToList();
            }
        }

        public async Task<List<ResultProductWithCategoryDto>> GetDealsAsync(CancellationToken cancellationToken)
        {
            const string query = $"""
                SELECT {ProductColumns}
                FROM Product p INNER JOIN Category c ON p.ProductCategory = c.CategoryID
                WHERE p.DealOfTheDay = 1
                """;
            using var connection = _context.CreateConnection();
            var command = new CommandDefinition(query, cancellationToken: cancellationToken);
            return (await connection.QueryAsync<ResultProductWithCategoryDto>(command)).AsList();
        }

        public async Task<ResultProductWithCategoryDto?> GetProductWithCategoryByIdAsync(int productId, CancellationToken cancellationToken)
        {
            const string query = $"""
                SELECT {ProductColumns}
                FROM Product p LEFT JOIN Category c ON p.ProductCategory = c.CategoryID
                WHERE p.ProductID = @productId
                """;
            using var connection = _context.CreateConnection();
            var command = new CommandDefinition(query, new { productId }, cancellationToken: cancellationToken);
            return await connection.QuerySingleOrDefaultAsync<ResultProductWithCategoryDto>(command);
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

        public async Task<bool?> UpdateProductAsync(int productId, UpdateProductDto updateProductDto)
        {
            const string query = """
                DECLARE @Changed TABLE (WasDealOfTheDay bit NOT NULL);
                UPDATE Product
                SET Title = @Title, Price = @Price, City = @City, District = @District,
                    Address = @Address, ProductCategory = @CategoryId, CoverImage = @CoverImage,
                    [Type] = @Type, DealOfTheDay = @DealOfTheDay
                OUTPUT ISNULL(DELETED.DealOfTheDay, 0) INTO @Changed
                WHERE ProductID = @productId;
                SELECT WasDealOfTheDay FROM @Changed;
                """;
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
                return await connection.QuerySingleOrDefaultAsync<bool?>(query, parameters);
            }
        }

        public async Task<bool?> DeleteProductAsync(int productId)
        {
            const string query = """
                DECLARE @Changed TABLE (WasDealOfTheDay bit NOT NULL);
                DELETE FROM Product
                OUTPUT ISNULL(DELETED.DealOfTheDay, 0) INTO @Changed
                WHERE ProductID = @productId;
                SELECT WasDealOfTheDay FROM @Changed;
                """;
            using (var connection = _context.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<bool?>(query, new { productId });
            }
        }

        public async Task<List<ResultProductAdvertByEmployeeDto>> GetProductsByEmployeeIdAsync(int employeeId)
        {
            const string query = $"""
                SELECT p.ProductID, p.Title, p.Price, p.Address, p.City, p.District, c.CategoryName, p.[Type], 
                p.CoverImage, p.DealOfTheDay, p.AdvertDate, p.EmployeeID AS EmployeeId, c.CategoryName
                FROM Product p 
                INNER JOIN Category c ON p.ProductCategory = c.CategoryID
                INNER JOIN Employee e ON p.EmployeeID = e.EmployeeID
                WHERE p.EmployeeID = @employeeId
                ORDER BY p.AdvertDate DESC, p.ProductID DESC;
                """;

            var parameters = new DynamicParameters();
            parameters.Add(@"employeeId", employeeId);
            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<ResultProductAdvertByEmployeeDto>(query, parameters);
                return products.ToList();
            }
        }
    }
}
