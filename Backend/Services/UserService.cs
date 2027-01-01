using Microsoft.Data.SqlClient;
using BusinessPanel.Models;
using BusinessPanel.Constants;

namespace BusinessPanel.Services;

public interface IUserService
{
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

}