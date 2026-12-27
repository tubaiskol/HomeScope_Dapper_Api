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

        public async Task<PagedProductSearchResultDto> SearchProductsAsync(ProductSearchQueryDto rawQuery, CancellationToken cancellationToken)
        {
            var normalized = rawQuery.Normalize();

            var orderBy = normalized.Sort switch
            {
                "price_asc" => "p.Price ASC, p.ProductID DESC",
                "price_desc" => "p.Price DESC, p.ProductID DESC",
                _ => "p.ProductID DESC"
            };

            const string whereClause = """
                WHERE (@LikePattern IS NULL
                       OR p.Title LIKE @LikePattern ESCAPE '\'
                       OR p.City LIKE @LikePattern ESCAPE '\'
                       OR p.District LIKE @LikePattern ESCAPE '\'
                       OR p.Address LIKE @LikePattern ESCAPE '\'
                       OR c.CategoryName LIKE @LikePattern ESCAPE '\')
                  AND (@Category IS NULL OR UPPER(LTRIM(RTRIM(c.CategoryName))) = UPPER(@Category))
                  AND (@City IS NULL OR UPPER(LTRIM(RTRIM(p.City))) = UPPER(@City))
                  AND (@Type IS NULL OR UPPER(LTRIM(RTRIM(p.[Type]))) = UPPER(@Type))
                  AND (@DealsOnly = 0 OR p.DealOfTheDay = 1)
                """;

            var likePattern = normalized.Q is null ? null : $"%{EscapeLike(normalized.Q)}%";
            var initialOffset = (normalized.Page - 1) * normalized.PageSize;

            var sql = $"""
                SELECT COUNT(*)
                FROM Product p
                INNER JOIN Category c ON p.ProductCategory = c.CategoryID
                {whereClause};

                SELECT DISTINCT LTRIM(RTRIM(c.CategoryName)) AS CategoryName
                FROM Product p
                INNER JOIN Category c ON p.ProductCategory = c.CategoryID
                WHERE c.CategoryName IS NOT NULL AND LTRIM(RTRIM(c.CategoryName)) <> ''
                ORDER BY CategoryName;

                SELECT DISTINCT LTRIM(RTRIM(p.City)) AS City
                FROM Product p
                WHERE p.City IS NOT NULL AND LTRIM(RTRIM(p.City)) <> ''
                ORDER BY City;

                SELECT {ProductColumns}
                FROM Product p
                INNER JOIN Category c ON p.ProductCategory = c.CategoryID
                {whereClause}
                ORDER BY {orderBy}
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                """;

            var parameters = new DynamicParameters();
            parameters.Add("LikePattern", likePattern);
            parameters.Add("Category", normalized.Category);
            parameters.Add("City", normalized.City);
            parameters.Add("Type", normalized.Type);
            parameters.Add("DealsOnly", normalized.DealsOnly ? 1 : 0);
            parameters.Add("Offset", initialOffset);
            parameters.Add("PageSize", normalized.PageSize);

            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));

            var totalCount = await multi.ReadSingleAsync<int>();
            var availableCategories = (await multi.ReadAsync<string>()).AsList();
            var availableCities = (await multi.ReadAsync<string>()).AsList();
            var items = (await multi.ReadAsync<ResultProductWithCategoryDto>()).AsList();

            var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)normalized.PageSize);
            var safePage = Math.Clamp(normalized.Page, 1, totalPages);

            if (totalCount > 0 && safePage != normalized.Page)
            {
                var clampedSql = $"""
                    SELECT {ProductColumns}
                    FROM Product p
                    INNER JOIN Category c ON p.ProductCategory = c.CategoryID
                    {whereClause}
                    ORDER BY {orderBy}
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                    """;
                parameters.Add("Offset", (safePage - 1) * normalized.PageSize);
                items = (await connection.QueryAsync<ResultProductWithCategoryDto>(
                    new CommandDefinition(clampedSql, parameters, cancellationToken: cancellationToken))).AsList();
            }

            return new PagedProductSearchResultDto
            {
                Items = items,
                AvailableCategories = availableCategories,
                AvailableCities = availableCities,
                CurrentPage = safePage,
                PageSize = normalized.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }

        private static string EscapeLike(string value)
            => value
                .Replace(@"\", @"\\", StringComparison.Ordinal)
                .Replace("%", @"\%", StringComparison.Ordinal)
                .Replace("_", @"\_", StringComparison.Ordinal)
                .Replace("[", @"\[", StringComparison.Ordinal);

        public async Task<ResultProductWithCategoryDto?> GetProductWithCategoryByIdAsync(int productId, CancellationToken cancellationToken)
        {
            const string query = $"""
                SELECT {ProductColumns},
                       e.Name AS EmployeeName,
                       e.Title AS EmployeeTitle,
                       e.Mail AS EmployeeMail,
                       e.PhoneNumber AS EmployeePhoneNumber,
                       e.ImageUrl AS EmployeeImageUrl
                FROM Product p
                LEFT JOIN Category c ON p.ProductCategory = c.CategoryID
                LEFT JOIN Employee e ON p.EmployeeID = e.EmployeeID AND e.Status = 1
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

        public async Task<List<ResultProductAdvertByEmployeeDto>> GetProductsByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            const string query = $"""
                SELECT {ProductColumns}, p.EmployeeID AS EmployeeId
                FROM Product p JOIN Category c ON p.ProductCategory = c.CategoryID
                JOIN Employee e ON e.EmployeeID = p.EmployeeID
                WHERE e.UserID = @userId AND e.Status = 1
                ORDER BY p.AdvertDate DESC, p.ProductID DESC
                """;
            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<ResultProductAdvertByEmployeeDto>(
                new CommandDefinition(query, new { userId }, cancellationToken: cancellationToken))).AsList();
        }

        public async Task<(bool Exists, int? EmployeeId)> GetProductOwnershipAsync(int productId, CancellationToken cancellationToken)
        {
            const string query = "SELECT EmployeeID FROM Product WHERE ProductID = @productId";
            using var connection = _context.CreateConnection();
            var rows = (await connection.QueryAsync<int?>(
                new CommandDefinition(query, new { productId }, cancellationToken: cancellationToken))).AsList();
            return rows.Count == 0 ? (false, null) : (true, rows[0]);
        }

        public async Task<ResultProductDto?> GetProductByIdForEmployeeAsync(int productId, int employeeId, CancellationToken cancellationToken)
        {
            const string query = """
                SELECT ProductID, ProductCategory AS CategoryId, Title, Price, City, District,
                       CoverImage, Address, [Type], DealOfTheDay
                FROM Product
                WHERE ProductID = @productId AND EmployeeID = @employeeId
                """;
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<ResultProductDto?>(
                new CommandDefinition(query, new { productId, employeeId }, cancellationToken: cancellationToken));
        }

        public async Task<int> CreateProductForEmployeeAsync(int employeeId, CreateProductDto createProductDto, CancellationToken cancellationToken)
        {
            const string query = """
                INSERT INTO Product (Title, Price, City, District, Address, ProductCategory, CoverImage, [Type], DealOfTheDay, EmployeeID)
                OUTPUT INSERTED.ProductID
                VALUES (@Title, @Price, @City, @District, @Address, @CategoryId, @CoverImage, @Type, 0, @EmployeeId)
                """;
            var parameters = new DynamicParameters();
            parameters.Add("Title", createProductDto.Title);
            parameters.Add("Price", createProductDto.Price);
            parameters.Add("City", createProductDto.City);
            parameters.Add("District", createProductDto.District);
            parameters.Add("Address", createProductDto.Address);
            parameters.Add("CategoryId", createProductDto.CategoryId);
            parameters.Add("CoverImage", createProductDto.CoverImage);
            parameters.Add("Type", createProductDto.Type);
            parameters.Add("EmployeeId", employeeId);

            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>(
                new CommandDefinition(query, parameters, cancellationToken: cancellationToken));
        }

        public async Task<bool?> UpdateProductForEmployeeAsync(int productId, int employeeId, UpdateProductDto updateProductDto, CancellationToken cancellationToken)
        {
            const string query = """
                DECLARE @Changed TABLE (WasDealOfTheDay bit NOT NULL);
                UPDATE Product
                SET Title = @Title, Price = @Price, City = @City, District = @District,
                    Address = @Address, ProductCategory = @CategoryId, CoverImage = @CoverImage,
                    [Type] = @Type
                OUTPUT ISNULL(DELETED.DealOfTheDay, 0) INTO @Changed
                WHERE ProductID = @productId AND EmployeeID = @employeeId;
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
            parameters.Add("productId", productId);
            parameters.Add("employeeId", employeeId);

            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<bool?>(
                new CommandDefinition(query, parameters, cancellationToken: cancellationToken));
        }

        public async Task<bool?> DeleteProductForEmployeeAsync(int productId, int employeeId, CancellationToken cancellationToken)
        {
            const string query = """
                DECLARE @Changed TABLE (WasDealOfTheDay bit NOT NULL);
                DELETE FROM Product
                OUTPUT ISNULL(DELETED.DealOfTheDay, 0) INTO @Changed
                WHERE ProductID = @productId AND EmployeeID = @employeeId;
                SELECT WasDealOfTheDay FROM @Changed;
                """;
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<bool?>(
                new CommandDefinition(query, new { productId, employeeId }, cancellationToken: cancellationToken));
        }

    }
}
