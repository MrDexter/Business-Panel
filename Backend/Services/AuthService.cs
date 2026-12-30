using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using BCrypt.Net;
using BusinessPanel.Constants;
using BusinessPanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace BusinessPanel.Services;

public interface IAuthService
{
    Task <bool> GenerateGUID (HttpContext context, string id);
    Task <bool> DeleteGUID (HttpContext context, string guid);
    Task<LoginResponse> RefreshToken (HttpContext context, string guid);
    Task <LoginResponse> AuthenticateUser (string username, string password, HttpContext context);
    Task LogoutUser (HttpContext context);
    Task<string> ResetPassword (ResetPassword req, HttpContext context);
    Task<bool> ChangePassword (ChangePassword req, HttpContext context);
    Task<UserDetails> GetUserDetails (string column, string filter);
}

public class AuthService : IAuthService
{
    private readonly string connectionString;
    private readonly string expectedSecret;
    private readonly ILogger<AuthService> _logger;
    public readonly ILoggingService logging;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    public AuthService(IConfiguration config, ILogger<AuthService> logger, ILoggingService loggingService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing Default Connection");
        expectedSecret = config["AuthTokens:ClientSecret"]!;  
        _logger = logger;
        logging = loggingService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<bool> GenerateGUID (HttpContext context, string id)
    {
        var guid = Guid.NewGuid().ToString();
        var expiry = DateTime.UtcNow.AddHours(24);
        using var connection = new SqlConnection(connectionString);
        {
          await connection.OpenAsync();
          var sql = "UPDATE users SET refreshToken = @guid, refreshTokenExpiry = @expiry WHERE steamid = @steamid AND isActive = 1";
          using var command = new SqlCommand(sql, connection);
          command.Parameters.AddWithValue("@guid", guid);
          command.Parameters.AddWithValue("@expiry", expiry);
          command.Parameters.AddWithValue("@steamid", id);
          int reader = await command.ExecuteNonQueryAsync();
          if (reader == 0)
            {
                return false;
            };
          var cookieOptions = new CookieOptions
          {
              HttpOnly = true,
              Secure = true,
              SameSite = SameSiteMode.None,
              Domain = context.Request.Host.Host.Contains("localhost") ? null : ".decspage.com",
              Expires = DateTime.UtcNow.AddHours(24)
          };
          context.Response.Cookies.Append("refreshToken", guid, cookieOptions);
          return true;
        };
    }
    public async Task<bool> DeleteGUID (HttpContext context, string guid)
    {
        using var connection = new SqlConnection(connectionString);
        {
          await connection.OpenAsync();
          var sql = "UPDATE users SET refreshToken = null, refreshTokenExpiry = null WHERE refreshToken = @guid AND isActive = 1";
          using var command = new SqlCommand(sql, connection);
          command.Parameters.AddWithValue("@guid", guid);
          int reader = await command.ExecuteNonQueryAsync();
          if (reader == 0)
            {
                return false;
            };
            context.Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Domain = context.Request.Host.Host.Contains("localhost") ? null : ".decspage.com",
            });
          return true;
        };
    }
    public async Task<LoginResponse> RefreshToken (HttpContext context, string guid)
    {
            var userDetails = await GetUserDetails("RefreshToken", guid) ?? throw new UnauthorizedAccessException("User Not Found!");
            var success = await GenerateGUID(context, userDetails.Email);
            if (success)
            {
                var token = "";
                var permissionsList = new Permissions(
                    AppPermissions.AdminPermissions   
                );
                var data = new LoginResponse(token, permissionsList);
                return data;
            };
            throw new InvalidOperationException("Failed to Generate GUID");
    }
    public async Task<LoginResponse> AuthenticateUser (string username, string password, HttpContext context)
    {
        var userDetails = await GetUserDetails("Username", username) ?? throw new UnauthorizedAccessException("Username Not Found!");
        if (!BCrypt.Net.BCrypt.Verify(password, userDetails.PasswordHash))
        {
            throw new UnauthorizedAccessException("Password is Incorrect!");
        }

        var success = await GenerateGUID(context, userDetails.Email);
        if (success)
        {
            var token = "";
            var permissionsList = new Permissions(
                AppPermissions.AdminPermissions   
            );
            var data = new LoginResponse(token, permissionsList);
            await logging.AuditLog("Logged In", null!, userDetails.Email, "");
            return data;
        };
        
        throw new InvalidOperationException("GUID Failed to Generate!");
    }  

    public async Task LogoutUser(HttpContext context)
    {
        if (context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {
            await DeleteGUID(context, guid);
        }
    }

    public async Task<string> ResetPassword(ResetPassword req, HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {   
            throw new InvalidDataException("Session token not found!");  
        };
        if (req.Password != req.ConfirmPassword)
        {
            throw new InvalidDataException("Passwords do not match");
        };
        var hashedPass = BCrypt.Net.BCrypt.HashPassword(req.Password);
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            var sql = "UPDATE users SET PasswordHash = @pass, changePassword = 0 WHERE RefreshToken = @guid AND isActive = 1";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@pass", hashedPass);
            command.Parameters.AddWithValue("@guid", guid);
            int reader = await command.ExecuteNonQueryAsync();
            if (reader == 0)
            {
                throw new InvalidDataException("Session not found or expired");
            };
        };
        var userDetails = await GetUserDetails("RefreshToken", guid!) ?? throw new InvalidDataException("Error Fetching user details");
        // var token = await GenerateToken(context, userDetails);
        await logging.AuditLog("Password Reset", null!, userDetails.Email, "");
        return "token"!;
    }
    public async Task<bool> ChangePassword(ChangePassword req, HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var guid))
        {   
            throw new InvalidDataException("Session token not found!");  
        };
        var userDetails = await GetUserDetails("RefreshToken", guid!) ?? throw new InvalidDataException("Error Updating User");
        if (!BCrypt.Net.BCrypt.Verify(req.OldPassword, userDetails.PasswordHash))
        {
            throw new InvalidDataException("Old Password is incorrect!");
        }        
        if (req.NewPassword != req.ConfirmNewPassword)
        {
            throw new InvalidDataException("Passwords do not match");
        };
        var hashedPass = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            var sql = "UPDATE users SET PasswordHash = @pass, changePassword = 0 WHERE RefreshToken = @guid AND isActive = 1";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@pass", hashedPass);
            command.Parameters.AddWithValue("@guid", guid);
            int reader = await command.ExecuteNonQueryAsync();
            if (reader > 0)
            {
                await logging.AuditLog("Password Change", null!, userDetails.Email, "");
                return true; 
            };
            throw new InvalidDataException("Session not found or expired");
        };
    }
    public async Task<UserDetails> GetUserDetails(string column, string filter)
    {       
        var allowedColumns = new[] { "Username", "SteamID", "RefreshToken" };
        if (!allowedColumns.Contains(column)) {
            throw new ArgumentException("Invalid search column.");
        }
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            var sql = $"SELECT id, Username, PasswordHash, AdminLevel, SteamID, changePassword, steamName, isActive FROM users WHERE {column} = @filter";
            using var command = new SqlCommand(sql, connection); 
            command.Parameters.AddWithValue("@filter", filter);
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                if (!Convert.ToBoolean(reader["isActive"])) throw new UnauthorizedAccessException("Account is disabled!");
                return new UserDetails(
                    int.Parse(reader["id"].ToString() ?? string.Empty),
                    reader["Username"].ToString() ?? string.Empty,
                    reader["PasswordHash"].ToString() ?? string.Empty,
                    reader["changePassword"].ToString() ?? string.Empty
                );
            };
            return null!;
        };
    }

/*     public async Task<IResult> OldGenerateToken(UserDetails userDetails)
    {
        if (!ctx.Request.Headers.TryGetValue("X-Auth-Secret", out var provided) ||
            !string.Equals(provided, expectedSecret, StringComparison.Ordinal))
        {
            return Results.Unauthorized();
        };

        var name  = ctx.Request.Query["name"].ToString();
        var group = ctx.Request.Query["group"].ToString();
        var perm = ctx.Request.Query["perms"].ToString();

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, name),
            new Claim("side", group),
            new Claim("scope", perm)
        };

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "UserLogin",
            audience: "UserLogin",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        return Results.Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token)
        }); 
    }  */
}