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
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace BusinessPanel.Services;

public interface IAuthService
{
    Task<AuthUserResponse> GetCurrentUserAsync(ClaimsPrincipal principal);
    Task <LoginResponse> LoginUserAsync(LoginRequest request);
    Task LogoutUserAsync();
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
    private readonly ApplicationDbContext _dbContext;
    public AuthService(IConfiguration config, ILogger<AuthService> logger, ILoggingService loggingService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ApplicationDbContext dbContext)
    {
        connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing Default Connection");
        expectedSecret = config["AuthTokens:ClientSecret"]!;  
        _logger = logger;
        logging = loggingService;
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
    }

    public async Task<AuthUserResponse> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        var user = await _userManager.GetUserAsync(principal);

        if (user is null || !user.IsActive)
            return null;

        var companyUser = await _dbContext.CompanyUsers
            .AsNoTracking()
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x =>
                x.UserId == user.Id &&
                x.IsActive &&
                x.Company.IsActive);

        if (companyUser is null)
            return null;

        var permissions = JsonSerializer.Deserialize<string[]>(
            companyUser.Permissions) ?? Array.Empty<string>();

        return new AuthUserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email ?? string.Empty,
            companyUser.CompanyId,
            companyUser.Company.Name,
            companyUser.IsOwner,
            permissions
        );
    }

    public async Task<LoginResponse> LoginUserAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Username);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true
        );

        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return new LoginResponse("Login successful.");
    }

    public async Task LogoutUserAsync()
    {
        await _signInManager.SignOutAsync();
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