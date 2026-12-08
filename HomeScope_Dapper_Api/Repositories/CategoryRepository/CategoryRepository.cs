using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;
using Dapper;

namespace HomeScope_Dapper_Api.Repositories.CategoryRepository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly Context _context;
        public CategoryRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateCategory(CreateCategoryDto categoryDto)
        {
            string query = "insert into Category (CategoryName, CategoryStatus) values (@categoryName, @categoryStatus)";
            var parameters = new DynamicParameters();
            parameters.Add(@"categoryName", categoryDto.CategoryName);
            parameters.Add(@"categoryStatus", true);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteCategory(int categoryId)
        {
            string query = "DELETE FROM Category WHERE CategoryId = @categoryId";
            var parameter = new DynamicParameters();
            parameter.Add("@categoryId", categoryId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameter);
            }
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            string query = "SELECT * FROM Category";
            using (var connection = _context.CreateConnection())
            {
                var categories = await connection.QueryAsync<ResultCategoryDto>(query);
                return categories.ToList();
            }
        }

        public async Task<GetCategoryDto?> GetCategoryByIdAsync(int categoryId)
        {
            string query = "SELECT * FROM Category WHERE CategoryId = @categoryId";
            var parameter = new DynamicParameters();
            parameter.Add(@"categoryId", categoryId);
            using (var connection = _context.CreateConnection())
            {
                var category = await connection.QueryFirstOrDefaultAsync<GetCategoryDto>(query, parameter);
                return category ;
            }
        }

        public async Task UpdateCategory(int categoryId, UpdateCategoryDto categoryDto)
        {
            string query = "UPDATE Category SET CategoryName=@categoryName, CategoryStatus=@categoryStatus where CategoryID=@categoryId";
            var parameters = new DynamicParameters();
            parameters.Add("@categoryId", categoryId);
            parameters.Add("@categoryName", categoryDto.CategoryName);
            parameters.Add("@categoryStatus", categoryDto.CategoryStatus);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
