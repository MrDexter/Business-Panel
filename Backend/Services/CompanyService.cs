using Microsoft.Data.SqlClient;
using BusinessPanel.Models;
using BusinessPanel.Constants;

namespace BusinessPanel.Services;

public interface ICompanyService
{
    Task <string> CreateCompany (string ID, string username, Boolean? steamLogin, HttpContext context);
    Task<bool> DeleteCompany (string id, HttpContext context);
}

public class CompanyService : ICompanyService
{
    private readonly string connectionString;
    private readonly string expectedSecret;
    private readonly ILogger<CompanyService> _logger;
    public readonly ILoggingService logging;
    public CompanyService(IConfiguration config, ILogger<CompanyService> logger, ILoggingService loggingService)
    {
        connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing Default Connection");
        expectedSecret = config["AuthTokens:ClientSecret"]!;  
        _logger = logger;
        logging = loggingService;
    }

    public async Task<string> CreateCompany(string ID, string username, Boolean? steamLogin, HttpContext context)
    {
        // Implementation for creating a company
        // This is a placeholder implementation and should be replaced with actual logic
        return "new-company-id";
    }

    public async Task<bool> DeleteCompany(string id, HttpContext context)
    {
        // Implementation for deleting a user
        // This is a placeholder implementation and should be replaced with actual logic
        return true;
    }

}