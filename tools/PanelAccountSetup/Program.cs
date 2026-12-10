using System.Data;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

if (args.Length != 1 || string.IsNullOrWhiteSpace(args[0]) || args[0].Length > 50)
    return Fail("Usage: dotnet run --project tools/PanelAccountSetup -- <username>");

var directory = new DirectoryInfo(AppContext.BaseDirectory);
while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "HomeScope_Dapper_Api/HomeScope_Dapper_Api.csproj")))
    directory = directory.Parent;
if (directory is null) return Fail("Run this tool from the HomeScope repository.");

var configuration = new ConfigurationBuilder()
    .SetBasePath(Path.Combine(directory.FullName, "HomeScope_Dapper_Api"))
    .AddJsonFile("appsettings.json")
    .AddJsonFile("appsettings.Development.json", optional: true)
    .AddJsonFile("appsettings.Local.json", optional: true)
    .AddEnvironmentVariables().Build();

try
{
    await using var connection = new SqlConnection(configuration.GetConnectionString("connection"));
    await connection.OpenAsync();
    using var lookup = new SqlCommand("""
        SELECT TOP (2) u.UserID, u.UserName, r.RoleName, u.PasswordHash
        FROM dbo.AppUser u JOIN dbo.AppRole r ON r.RoleID = u.UserRole
        WHERE u.UserName = @username
        """, connection);
    lookup.Parameters.Add("username", SqlDbType.NVarChar, 50).Value = args[0];
    PanelAccount account;
    await using (var reader = await lookup.ExecuteReaderAsync())
    {
        if (!await reader.ReadAsync()) return Fail("Account not found.");
        account = new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
        var hasPassword = !reader.IsDBNull(3) && !string.IsNullOrEmpty(reader.GetString(3));
        if (await reader.ReadAsync()) return Fail("The username is not unique.");
        if (account.Role is not ("Admin" or "Agent")) return Fail("Only existing Admin or Agent accounts can be initialized.");
        if (hasPassword) return Fail("This account already has a password. No changes were made.");
    }

    Console.WriteLine($"Database: {connection.Database}; Account: {account.UserName}; Role: {account.Role}");
    var password = ReadPassword("New password (8-128 characters): ");
    if (string.IsNullOrWhiteSpace(password) || password.Length is < 8 or > 128)
        return Fail("Use a password between 8 and 128 characters.");
    var confirmation = ReadPassword("Confirm password: ");
    if (password != confirmation) return Fail("Passwords do not match. No changes were made.");

    var hash = new PasswordHasher<PanelAccount>().HashPassword(account, password);
    using var update = new SqlCommand("""
        UPDATE dbo.AppUser SET PasswordHash = @hash
        WHERE UserID = @userId AND (PasswordHash IS NULL OR DATALENGTH(PasswordHash) = 0)
            AND UserRole = (SELECT RoleID FROM dbo.AppRole WHERE RoleName = @role);
        """, connection);
    update.Parameters.Add("hash", SqlDbType.NVarChar, 512).Value = hash;
    update.Parameters.Add("userId", SqlDbType.Int).Value = account.UserId;
    update.Parameters.Add("role", SqlDbType.NVarChar, 50).Value = account.Role;
    if (await update.ExecuteNonQueryAsync() != 1)
        return Fail("The account changed during setup. No password was overwritten.");

    Console.WriteLine($"Password initialized for {account.UserName}. Role remains {account.Role}.");
    return 0;
}
catch (SqlException)
{
    return Fail("Database operation failed. Check the API database settings and the PasswordHash column size.");
}

static string ReadPassword(string prompt)
{
    Console.Write(prompt);
    if (Console.IsInputRedirected) return Console.ReadLine() ?? string.Empty;
    var password = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password.ToString(); }
        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0) password.Length--;
        }
        else if (!char.IsControl(key.KeyChar)) password.Append(key.KeyChar);
    }
}

static int Fail(string message) { Console.Error.WriteLine(message); return 1; }
record PanelAccount(int UserId, string UserName, string Role);
