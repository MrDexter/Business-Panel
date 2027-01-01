using BusinessPanel.Models;
using BusinessPanel.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace BusinessPanel.Endpoints;

public static class AuthEndpoints
{
    public static object MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Authentication");

        group.MapGet("/me", async (HttpContext context, IAuthService auth) =>
        {
            var user = await auth.GetCurrentUserAsync(context);

            return user is null ? Results.Unauthorized() : Results.Ok(user);
        })
        .RequireAuthorization();

        group.MapPost("/extend-session", async (HttpContext context, IAuthService auth) =>
        {
            try
            {
                var expiresAt = await auth.ExtendSessionAsync(context);

                return Results.Ok(new { expiresAt });
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
        })
        .RequireAuthorization();

        group.MapPost("/login", async (LoginRequest request, IAuthService auth) =>
        {
            try
            {
                var data = await auth.LoginUserAsync(request);
                return Results.Ok(data);
            }
            catch (UnauthorizedAccessException error)
            {
                return Results.Json(new { message = error.Message }, statusCode: 401);
            }
        })
        .AllowAnonymous()
        .RequireRateLimiting("authentication");

        group.MapPost("/logout", async (IAuthService auth) =>
        {
            await auth.LogoutUserAsync();

            return Results.Ok(new
            {
                message = "Logged out successfully."
            });
        })
        .RequireAuthorization();

        group.MapPost("/forgot-password", async (ForgotPasswordRequest request, IAuthService auth) =>
        {
            return Results.Ok(await auth.ForgotPasswordAsync(request));
        })
        .AllowAnonymous();

        group.MapPost("/reset-password", async (ResetPasswordRequest request, IAuthService auth) =>
        {
            try
            {
                return Results.Ok(await auth.ResetPasswordAsync(request));
            }
            catch (UnauthorizedAccessException error)
            {
                return Results.BadRequest(new { message = error.Message });
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { message = error.Message });
            }
        })
        .AllowAnonymous()
        .RequireRateLimiting("authentication");

        group.MapPost("/change-password", async (ChangePasswordRequest request, IAuthService auth, HttpContext context) =>
        {
            try
            {
                return Results.Ok(
                    await auth.ChangePasswordAsync(request, context.User)
                );
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { message = error.Message });
            }
        })
        .RequireAuthorization();


        return app;
    }
}