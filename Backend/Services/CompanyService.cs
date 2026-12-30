using BusinessPanel.Constants;
using BusinessPanel.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BusinessPanel.Services;

public interface ICompanyService
{
    Task <IResult> RegisterCompanyAsync(RegisterCompanyRequest request);
    Task<bool> DeleteCompany (string id, HttpContext context);
}

public class CompanyService : ICompanyService
{
    private readonly string connectionString;
    private readonly string expectedSecret;
    private readonly ILogger<CompanyService> _logger;
    public readonly ILoggingService logging;
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public CompanyService(IConfiguration config, ILogger<CompanyService> logger, ILoggingService loggingService, ApplicationDbContext dbContext, UserManager<ApplicationUser> userManager)
    {
        connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing Default Connection");
        expectedSecret = config["AuthTokens:ClientSecret"]!;  
        _logger = logger;
        logging = loggingService;
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task<IResult> RegisterCompanyAsync(RegisterCompanyRequest request)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName =request.LastName.Trim(),
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();

            return Results.BadRequest(new
            {
                message = "Unable to create account...",
                errors = result.Errors.Select(e => new
                {
                    e.Code,
                    e.Description
                })
            });
        }

        var company = new Company
        {
            Name = request.CompanyName.Trim(),
            IsActive = true
        };

        _dbContext.Companies.Add(company);

        var companyUser = new CompanyUser
        {
            UserId = user.Id,
            CompanyId = company.Id,
            IsOwner = true,
            IsActive = true,
            Permissions = "[]"
        };

        _dbContext.CompanyUsers.Add(companyUser);

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return Results.Ok(new
        {
            message = "Company Registered Successfully",
            companyId = company.Id
        });
    }

    public async Task<bool> DeleteCompany(string id, HttpContext context)
    {
        // Implementation for deleting a user
        // This is a placeholder implementation and should be replaced with actual logic
        return true;
    }

}