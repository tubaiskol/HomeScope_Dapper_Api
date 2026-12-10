using System.Data;
using Dapper;
using HomeScope_Dapper_Api.DTOs.LoginDTOs;
using HomeScope_Dapper_Api.Models;
using HomeScope_Dapper_Api.Models.DapperContext;
using Microsoft.Data.SqlClient;

namespace HomeScope_Dapper_Api.Repositories.UserRepository
{
    public class UserRepository(Context context) : IUserRepository
    {
        public async Task<AccountProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken)
        {
            const string query = """
                SELECT u.UserID AS UserId, u.UserName, u.Name, u.Email, r.RoleName AS Role
                FROM AppUser u JOIN AppRole r ON u.UserRole = r.RoleID
                WHERE u.UserID = @userId
                """;
            using var connection = context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<AccountProfileDto>(
                new CommandDefinition(query, new { userId }, cancellationToken: cancellationToken));
        }

        public async Task<int?> GetEmployeeIdAsync(int userId, CancellationToken cancellationToken)
        {
            const string query = "SELECT EmployeeID FROM Employee WHERE UserID = @userId AND Status = 1";
            using var connection = context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<int?>(
                new CommandDefinition(query, new { userId }, cancellationToken: cancellationToken));
        }

        public async Task<List<HomeScope_Dapper_Api.DTOs.EmployeeDTOs.AgentAccountDto>> GetAgentAccountsAsync(CancellationToken cancellationToken)
        {
            const string query = """
                SELECT u.UserID AS UserId, u.UserName FROM AppUser u
                JOIN AppRole r ON r.RoleID = u.UserRole WHERE r.RoleName = 'Agent' ORDER BY u.UserName
                """;
            using var connection = context.CreateConnection();
            return (await connection.QueryAsync<HomeScope_Dapper_Api.DTOs.EmployeeDTOs.AgentAccountDto>(
                new CommandDefinition(query, cancellationToken: cancellationToken))).AsList();
        }

        public async Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            const string query = """
                SELECT TOP (2) u.UserID, u.UserName, u.PasswordHash, r.RoleName AS Role
                FROM AppUser u LEFT JOIN AppRole r ON u.UserRole = r.RoleID
                WHERE u.UserName = @username
                """;
            using var connection = context.CreateConnection();
            var users = (await connection.QueryAsync<AppUser>(
                new CommandDefinition(query, new { username }, cancellationToken: cancellationToken))).AsList();
            return users.Count == 1 ? users[0] : null;
        }

        public async Task<int?> CreateAsync(CreateRegisterDto dto, string passwordHash, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)context.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            const string query = """
                IF EXISTS (SELECT 1 FROM AppUser WITH (UPDLOCK, HOLDLOCK) WHERE UserName = @Username)
                    SELECT CAST(NULL AS int);
                ELSE
                BEGIN
                    DECLARE @RoleId int = (SELECT RoleID FROM AppRole WHERE RoleName = 'Member');
                    IF @RoleId IS NULL THROW 50001, 'The Member role must be configured.', 1;
                    INSERT INTO AppUser (UserName, PasswordHash, Name, Email, UserRole)
                    VALUES (@Username, @passwordHash, @Name, @Email, @RoleId);
                    SELECT CAST(SCOPE_IDENTITY() AS int);
                END
                """;
            var userId = await connection.QuerySingleAsync<int?>(new CommandDefinition(query,
                new { dto.Username, passwordHash, dto.Name, dto.Email }, transaction, cancellationToken: cancellationToken));
            transaction.Commit();
            return userId;
        }

        public async Task<bool> UpdatePasswordHashAsync(int userId, string oldHash, string newHash, CancellationToken cancellationToken)
        {
            const string query = """
                UPDATE AppUser SET PasswordHash = @newHash
                WHERE UserID = @userId AND PasswordHash COLLATE Latin1_General_100_BIN2 = @oldHash
                """;
            using var connection = context.CreateConnection();
            return await connection.ExecuteAsync(new CommandDefinition(query, new { userId, oldHash, newHash },
                cancellationToken: cancellationToken)) == 1;
        }
    }
}
