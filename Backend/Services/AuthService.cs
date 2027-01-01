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
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.WebUtilities;

namespace BusinessPanel.Services;

public interface IAuthService
{
    Task<AuthUserResponse?> GetCurrentUserAsync(HttpContext context);
    Task<DateTimeOffset> ExtendSessionAsync(HttpContext context);
    Task<LoginResponse> LoginUserAsync(LoginRequest request);
    Task LogoutUserAsync();
    Task<PasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<PasswordResponse> ResetPasswordAsync(ResetPasswordRequest request);
    Task<PasswordResponse> ChangePasswordAsync(ChangePasswordRequest request, ClaimsPrincipal principal);
}

public class AuthService : IAuthService
{
    private readonly string connectionString;
    private readonly ILogger<AuthService> _logger;
    public readonly ILoggingService logging;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IOptionsMonitor<CookieAuthenticationOptions> _cookieOptions;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    public AuthService(IConfiguration config, ILogger<AuthService> logger, ILoggingService loggingService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ApplicationDbContext dbContext, IOptionsMonitor<CookieAuthenticationOptions> cookieOptions, IEmailTemplateService emailTemplateService, IEmailService emailService)
    {
        connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing Default Connection");
        _configuration = config;
        _logger = logger;
        logging = loggingService;
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
        _cookieOptions = cookieOptions;
        _emailTemplateService = emailTemplateService;
        _emailService = emailService;

    }

    public async Task<AuthUserResponse?> GetCurrentUserAsync(HttpContext context)
    {
        var user = await _userManager.GetUserAsync(context.User);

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

        var authentication = await context.AuthenticateAsync(IdentityConstants.ApplicationScheme);

        return new AuthUserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email ?? string.Empty,
            companyUser.CompanyId,
            companyUser.Company.Name,
            companyUser.IsOwner,
            permissions,
            authentication.Properties?.ExpiresUtc
        );
    }

    public async Task<DateTimeOffset> ExtendSessionAsync(HttpContext context)
    {
        var user = await _userManager.GetUserAsync(context.User);

        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException();

        var lifetime = _cookieOptions
            .Get(IdentityConstants.ApplicationScheme)
            .ExpireTimeSpan;

        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.Add(lifetime);

        await _signInManager.SignInAsync(
            user,
            new AuthenticationProperties
            {
                IsPersistent = false,
                IssuedUtc = now,
                ExpiresUtc = expiresAt
            }
        );

        return expiresAt;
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

    public async Task<PasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is not null && user.IsActive)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var frontendUrl = _configuration["App:FrontendUrl"]
                ?? throw new InvalidOperationException("Frontend URL is missing.");

            var resetUrl = QueryHelpers.AddQueryString($"{frontendUrl.TrimEnd('/')}/reset-password",
                new Dictionary<string, string?>
                {
                    ["email"] = user.Email,
                    ["token"] = encodedToken
                }
            );

            const string subject = "Reset your Business Panel password";

            var html = await _emailTemplateService.RenderAsync(
                "PasswordReset",
                subject,
                new Dictionary<string, string>
                {
                    ["FirstName"] = user.FirstName,
                    ["ResetUrl"] = resetUrl,
                    ["ExpiryMinutes"] = "30"
                }
            );

            await _emailService.SendEmailAsync(
                user.Email!,
                subject,
                html
            );
        }

        return new PasswordResponse(
            "If an account exists, a password reset link will be sent."
        );
    }

    public async Task<PasswordResponse> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Invalid password reset request."
            );
        }

        var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));

        var result = await _userManager.ResetPasswordAsync(
            user,
            token,
            request.NewPassword
        );

        if (!result.Succeeded)
        {
            if (result.Errors.Any(x => x.Code == "InvalidToken"))
            {
                throw new InvalidOperationException(
                    "This password reset link is invalid or has expired. " +
                    "Please request a new one."
                );
            }

            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(x => x.Description))
            );
        }

        return new PasswordResponse("Password reset successfully.");
    }

    public async Task<PasswordResponse> ChangePasswordAsync(ChangePasswordRequest request, ClaimsPrincipal principal)
    {
        var user = await _userManager.GetUserAsync(principal);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Invalid user."
            );
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword
        );

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description))
            );
        }

        await _signInManager.RefreshSignInAsync(user);

        return new PasswordResponse(
            "Password changed successfully."
        );
    }
}