using Scalar.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Azure.Communication.Email;
using BusinessPanel.Endpoints;
using BusinessPanel.Services;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));



builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // User settings
    options.User.RequireUniqueEmail = true;

    // Password settings
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Account lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Enable once email verification is implemented
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__Host-BusinessPanel.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.Path = "/";

    options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
    options.SlidingExpiration = true;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.Configure<DataProtectionTokenProviderOptions>(
    options =>
    {
        options.TokenLifespan = TimeSpan.FromMinutes(30);
    }
);

builder.Services.AddSingleton<EmailClient>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();

    var connectionString = configuration["Email:ConnectionString"]
        ?? throw new InvalidOperationException(
            "Email connection string is missing.");

    return new EmailClient(connectionString);
});


builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.AddFixedWindowLimiter("authentication", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});

builder.Services.AddOpenApi();
builder.Services.AddAuthorization();
builder.Services.AddValidation();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILoggingService, LoggingService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEmailTemplateService, EmailTemplateService>();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Business Panel API";
        document.Info.Version = "v0.0.0";
        document.Info.Description = "Service to view, update and export Buesiness Panel data. This API is intended for internal use only.";
        document.Tags = new HashSet<OpenApiTag>
        {
            new() { Name = "Authentication", Description = "User authentication and session management." },
            new() { Name = "Company Management", Description = "Company configuration and membership management." },
            new() { Name = "User Management", Description = "User accounts, invitations and account administration." },
            new() { Name = "Permissions", Description = "Company-specific user permissions and access control." },
            new() { Name = "Customer Management", Description = "Customer records and associated business information." },
            new() { Name = "Supplier Management", Description = "Supplier records and associated business information." },
            new() { Name = "Product Management", Description = "Products, services and pricing management." },
            new() { Name = "Invoice Management", Description = "Invoice creation, management and export." },
            new() { Name = "Expense Management", Description = "Business expenses and associated records." },
            new() { Name = "Audit Logs", Description = "Security events, user activity and business audit trails." }
        };
        return Task.CompletedTask;
    });
});

// Cors for Frontend Support
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "https://ops.decspage.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi();
app.MapScalarApiReference();
app.MapAuthEndpoints();
app.MapCompanyManagementEndpoints();
app.MapUserManagementEndpoints();
app.UseRateLimiter();

app.MapGet("/", () => Results.Redirect("/scalar/")).ExcludeFromDescription();

app.Run();
