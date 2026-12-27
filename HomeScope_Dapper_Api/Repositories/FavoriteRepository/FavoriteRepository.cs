using Dapper;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.FavoriteRepository
{
    public class FavoriteRepository(Context context) : IFavoriteRepository
    {
        private static readonly SemaphoreSlim TableInitLock = new(1, 1);
        private static volatile bool _tableEnsured;

        private const string EnsureTableSql = """
            IF OBJECT_ID(N'dbo.UserFavorite', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.UserFavorite
                (
                    FavoriteID int IDENTITY(1, 1) NOT NULL
                        CONSTRAINT PK_UserFavorite PRIMARY KEY,
                    UserID int NOT NULL
                        CONSTRAINT FK_UserFavorite_AppUser FOREIGN KEY REFERENCES dbo.AppUser(UserID) ON DELETE CASCADE,
                    ProductID int NOT NULL
                        CONSTRAINT FK_UserFavorite_Product FOREIGN KEY REFERENCES dbo.Product(ProductID) ON DELETE CASCADE,
                    CreatedAt datetime2(0) NOT NULL
                        CONSTRAINT DF_UserFavorite_CreatedAt DEFAULT (SYSUTCDATETIME())
                );
            END

            IF NOT EXISTS (
                SELECT 1
                FROM sys.indexes
                WHERE name = N'UX_UserFavorite_UserID_ProductID'
                  AND object_id = OBJECT_ID(N'dbo.UserFavorite')
            )
            BEGIN
                CREATE UNIQUE INDEX UX_UserFavorite_UserID_ProductID
                    ON dbo.UserFavorite (UserID, ProductID);
            END
            """;

        private async Task EnsureTableExistsAsync(CancellationToken cancellationToken)
        {
            if (_tableEnsured)
            {
                return;
            }

            await TableInitLock.WaitAsync(cancellationToken);
            try
            {
                if (_tableEnsured)
                {
                    return;
                }

                using var connection = context.CreateConnection();
                await connection.ExecuteAsync(new CommandDefinition(EnsureTableSql, cancellationToken: cancellationToken));
                _tableEnsured = true;
            }
            finally
            {
                TableInitLock.Release();
            }
        }

        public async Task<List<ResultProductWithCategoryDto>> GetFavoritesByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            await EnsureTableExistsAsync(cancellationToken);

            const string query = """
                SELECT p.ProductID, p.Title, p.Price, p.Address, p.City, p.District,
                       c.CategoryName, p.[Type], p.CoverImage, p.DealOfTheDay, p.AdvertDate
                FROM dbo.UserFavorite uf
                INNER JOIN dbo.Product p ON p.ProductID = uf.ProductID
                LEFT JOIN dbo.Category c ON p.ProductCategory = c.CategoryID
                WHERE uf.UserID = @userId
                ORDER BY uf.CreatedAt DESC, uf.FavoriteID DESC
                """;

            using var connection = context.CreateConnection();
            var command = new CommandDefinition(query, new { userId }, cancellationToken: cancellationToken);
            return (await connection.QueryAsync<ResultProductWithCategoryDto>(command)).AsList();
        }

        public async Task<List<int>> GetFavoriteProductIdsByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            await EnsureTableExistsAsync(cancellationToken);

            const string query = """
                SELECT uf.ProductID
                FROM dbo.UserFavorite uf
                INNER JOIN dbo.Product p ON p.ProductID = uf.ProductID
                WHERE uf.UserID = @userId
                """;

            using var connection = context.CreateConnection();
            var command = new CommandDefinition(query, new { userId }, cancellationToken: cancellationToken);
            return (await connection.QueryAsync<int>(command)).AsList();
        }

        public async Task<bool> AddFavoriteAsync(int userId, int productId, CancellationToken cancellationToken)
        {
            await EnsureTableExistsAsync(cancellationToken);

            const string query = """
                IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE ProductID = @productId)
                BEGIN
                    SELECT CAST(0 AS bit);
                    RETURN;
                END

                IF NOT EXISTS (
                    SELECT 1 FROM dbo.UserFavorite WITH (UPDLOCK, HOLDLOCK)
                    WHERE UserID = @userId AND ProductID = @productId
                )
                BEGIN
                    INSERT INTO dbo.UserFavorite (UserID, ProductID)
                    VALUES (@userId, @productId);
                END

                SELECT CAST(1 AS bit);
                """;

            using var connection = context.CreateConnection();
            var command = new CommandDefinition(query, new { userId, productId }, cancellationToken: cancellationToken);
            return await connection.QuerySingleAsync<bool>(command);
        }

        public async Task RemoveFavoriteAsync(int userId, int productId, CancellationToken cancellationToken)
        {
            await EnsureTableExistsAsync(cancellationToken);

            const string query = """
                DELETE FROM dbo.UserFavorite
                WHERE UserID = @userId AND ProductID = @productId
                """;

            using var connection = context.CreateConnection();
            var command = new CommandDefinition(query, new { userId, productId }, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }
    }
}
