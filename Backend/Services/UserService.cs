using Microsoft.Data.SqlClient;
using BusinessPanel.Models;
using BusinessPanel.Constants;

namespace BusinessPanel.Services;

public interface IUserService
{
    Task <string> CreateUser (string ID, string username, HttpContext context);
    Task<bool> DeleteUser (string id, HttpContext context);

    Task<string> AdminResetPassword (string id, HttpContext context);
    Task ChangePermissions(string ID, IEnumerable<string> permissions, HttpContext context);
}

public class UserService : IUserService
{
    private readonly string connectionString;
    private readonly string expectedSecret;
    private readonly ILogger<UserService> _logger;
    public readonly ILoggingService logging;
    public readonly IAuthService authService;
    public UserService(IConfiguration config, ILogger<UserService> logger, ILoggingService loggingService, IAuthService auth)
    {
        connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing Default Connection");
        expectedSecret = config["AuthTokens:ClientSecret"]!;  
        _logger = logger;
        logging = loggingService;
        authService = auth;
    }

    public async Task<string> CreateUser (string ID, string username, HttpContext context)
    {
        UserDetails? userDetails = null;
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {   
            throw new InvalidDataException("Session token not found!"); // Request not from a Logged in user
        };
        userDetails = await authService.GetUserDetails("RefreshToken", guid!) ?? throw new InvalidDataException("Error Fetching user details");
        try {
            var password = GenerateRandomPassword();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password); 
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var sql = "INSERT INTO users (UserName, PasswordHash, AdminLevel, SteamID, changePassword, steamName) VALUES (@username, @passwordHash, 0, @SteamID, @changePass, @steamName)";
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@passwordHash", passwordHash);
                command.Parameters.AddWithValue("@steamID", ID);
                command.Parameters.AddWithValue("@changePass", 1);
                await command.ExecuteNonQueryAsync();
            };
            await logging.AuditLog("User Create", ID, userDetails?.Email ?? "Steam Login", "");
            return password; 
        } catch (SqlException error) when (error.Number == 2627 || error.Number == 2601) // Duplicate Entry for Username or SteamID
        {
            if (error.Message.Contains("UQ_Users_SteamID"))
                throw new ApiException("This Steam ID already exists", "STEAMID_EXISTS");
                
            if (error.Message.Contains("UQ_Users_Username"))
                throw new ApiException("This Username already exists", "USERNAME_EXISTS");


            throw new InvalidOperationException("A record with these details already exists.");
        };
    }
    public async Task<bool>DeleteUser(string ID, HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {   
            throw new InvalidDataException("Session token not found!"); // Request not from a Logged in user
        };
        var userDetails = await authService.GetUserDetails("RefreshToken", guid!) ?? throw new InvalidDataException("Error Fetching user details");
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            var sql = "UPDATE users SET isActive = 0, deletedAt = @date WHERE SteamID = @id AND isActive = 1";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", ID);
            command.Parameters.AddWithValue("@date", DateTime.UtcNow);
            int reader = await command.ExecuteNonQueryAsync();
            if (reader > 0)
                await logging.AuditLog("User Disabled", ID, userDetails.Email, "");
                return true;
        };
        throw new InvalidDataException("User not Found");
    }
    public async Task<string> AdminResetPassword (string ID, HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {   
            throw new InvalidDataException("Session token not found!"); // Request not from a logged in user
        };    
        var userDetails = await authService.GetUserDetails("RefreshToken", guid!) ?? throw new InvalidDataException("Error Fetching user details");    
        var password = GenerateRandomPassword();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password); 
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            var sql = "UPDATE users SET PasswordHash = @passwordHash, ChangePassword = 1, isActive = 1 WHERE SteamID = @steamID";
            var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@passwordHash", passwordHash);
            command.Parameters.AddWithValue("@steamID", ID);
            int reader = await command.ExecuteNonQueryAsync();
            if (reader > 0)
                await logging.AuditLog("User Account Reset", ID, userDetails.Email, "");
                return password;
        };
        throw new InvalidDataException("Failed to Update Password"); 
    }

    public async Task ChangePermissions(string ID, IEnumerable<string> permissions, HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {   
            throw new InvalidDataException("Session token not found!"); // Request not from a logged in user
        };    
        var userDetails = await authService.GetUserDetails("RefreshToken", guid!) ?? throw new InvalidDataException("Error Fetching user details");    
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            var sql = "UPDATE users SET Permissions = @permissions WHERE Email = @Email";
            var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@permissions", string.Join(",", permissions));
            command.Parameters.AddWithValue("@Email", ID);
            int reader = await command.ExecuteNonQueryAsync();
            if (reader > 0)
                await logging.AuditLog("User Permissions Changed", ID, userDetails.Email, $"New Permissions: {string.Join(",", permissions)}");
                return;
        };
        throw new InvalidDataException("Failed to Update Permissions"); 
    }

    private static string GenerateRandomPassword(int length = 12)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%^&*";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

}