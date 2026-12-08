using Dapper;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.DTOs.StatisticsDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.StatisticsRepository
{
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly Context _context;
        public StatisticsRepository(Context context)
        {
            _context = context;
        }

        public int ApartmentCount()
        {
            string query = "SELECT COUNT(*) FROM Product p inner join Category c on p.ProductCategory = c.CategoryID WHERE c.CategoryName = 'Apartment'";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<int>(query);
                return result;
            }
        }

        public int ProductCount()
        {
            string query = "SELECT COUNT(*) FROM Product";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<int>(query);
                return result;
            }
        }

        public ResultListingPriceAveragesDto GetListingPriceAverages()
        {
            const string query = """
                SELECT
                    COALESCE(AVG(p.Price), 0) AS AverageProductPrice,
                    AVG(CASE WHEN UPPER(LTRIM(RTRIM(p.[Type]))) = 'FOR SALE'
                             THEN CAST(p.Price AS decimal(19, 4)) END) AS AverageSalePrice,
                    AVG(CASE WHEN UPPER(LTRIM(RTRIM(p.[Type]))) = 'FOR RENT'
                             THEN CAST(p.Price AS decimal(19, 4)) END) AS AverageMonthlyRent
                FROM Product p
                """;

            using (var connection = _context.CreateConnection())
            {
                return connection.QuerySingle<ResultListingPriceAveragesDto>(query);
            }
        }

        public int CategoryCount()
        {
            string query = "SELECT COUNT(*) FROM Category";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<int>(query);
                return result;
            }

        }
        public int ActiveCategoryCount()
        {
            string query = "SELECT COUNT(*) FROM Category WHERE CategoryStatus = 1";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<int>(query);
                return result;
            }
        }
        public int InactiveCategoryCount()
        {
            string query = "SELECT COUNT(*) FROM Category WHERE CategoryStatus = 0";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<int>(query);
                return result;
            }
        }

        public string GetCategoryWithMostProducts()
        {
            string query = @"
            SELECT TOP 1 c.CategoryName
            FROM Product p
            INNER JOIN Category c ON p.ProductCategory = c.CategoryID
            GROUP BY c.CategoryID, c.CategoryName
            ORDER BY COUNT(*) DESC, c.CategoryID ASC";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<string>(query);
                return result;
            }

        }

        public int CityWithMostProductsCount()
        {
            string query = @"
                SELECT TOP 1 COUNT(*)
                FROM Product
                GROUP BY City
                ORDER BY COUNT(*) DESC, City ASC";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<int>(query);
                return result;
            }
        }

        public string GetCityWithMostProducts()
        {
            string query = @"
                SELECT TOP 1 City
                FROM Product
                GROUP BY City
                ORDER BY COUNT(*) DESC, City ASC";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<string>(query);
                return result;
            }
        }

        public string GetEmployeeWithMostProducts()
        {
            string query = @"
                SELECT TOP 1 e.Name
                FROM Product p
                INNER JOIN Employee e ON p.EmployeeID = e.EmployeeID
                GROUP BY e.EmployeeID, e.Name
                ORDER BY COUNT(*) DESC, e.EmployeeID ASC";
            using (var connection = _context.CreateConnection())
            {
                var result = connection.QueryFirstOrDefault<string>(query);
                return result ?? "Employee not found";
            }
        }

        public async Task<List<ResultProductWithCategoryDto>> GetLatestProductsAsync()
        {
            string query = @"
                SELECT TOP 5
                    p.ProductID,
                    p.Title,
                    p.Price,
                    p.City,
                    p.District,
                    c.CategoryName,
                    p.CoverImage,
                    p.Address,
                    p.[Type],
                    p.DealOfTheDay,
                    p.AdvertDate
                FROM Product p
                LEFT JOIN Category c ON p.ProductCategory = c.CategoryID
                ORDER BY p.ProductID DESC";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductWithCategoryDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultCategoryStatisticsDto>> GetProductCountByCategoryAsync()
        {
            string query = @"
                SELECT
                    c.CategoryName,
                    COUNT(p.ProductID) AS ProductCount
                FROM Category c
                LEFT JOIN Product p ON c.CategoryID = p.ProductCategory
                GROUP BY c.CategoryID, c.CategoryName
                ORDER BY ProductCount DESC, c.CategoryID ASC";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultCategoryStatisticsDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultListingTypeStatisticsDto>> GetProductCountByTypeAsync()
        {
            string query = @"
                SELECT
                    p.[Type] AS [Type],
                    COUNT(*) AS ProductCount
                FROM Product p
                GROUP BY p.[Type]
                ORDER BY ProductCount DESC, p.[Type] ASC";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultListingTypeStatisticsDto>(query);
                return values.ToList();
            }
        }

    }
}
