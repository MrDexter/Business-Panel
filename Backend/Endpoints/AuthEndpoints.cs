using BusinessPanel.Models;
using BusinessPanel.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace BusinessPanel.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Authentication");

/*         group.MapPost("/generateToken", (HttpContext ctx, IAuthenticationService auth) =>
        {
            // var result = auth.GenerateToken(ctx);
            Results.Ok();
        })
        .RequireAuthorization()
        .WithSummary("Generate a JWT Token")
        .WithDescription("Generate a new JWT Token with specified params. Requires Auth Secret")
        .Produces(200); */

        group.MapPost("/refreshToken", async(HttpContext context, IAuthService auth) =>
        {
            if (!context.Request.Cookies.TryGetValue("refreshToken", out var oldGuid))
            {
                return Results.Unauthorized(); // no token exists, user needs to log back in
            };
            try {
                var data = await auth.RefreshToken(context, oldGuid);
                return Results.Ok(data);
            } catch (InvalidOperationException error)
            {
                return Results.Json(new { message = error.Message}, statusCode: 500);
            }
        })
        .WithSummary("Refresh a JWT Token")
        .WithDescription("Refresh a JWT Token. Requires JWT Token")
        .Produces<LoginResponse>(200);

        group.MapPost("/login", async (LoginRequest req, IAuthService auth, HttpContext context) =>
        {
            try {
                var data = await auth.AuthenticateUser(req.Username, req.Password, context);
                return Results.Ok(data);   
            } catch (UnauthorizedAccessException error)
            {
                return Results.BadRequest(new {message = error.Message});
            } catch (InvalidOperationException error)
            {
                return Results.Json(new { message = error.Message}, statusCode: 500);
            }
        })
        .AllowAnonymous()
        .WithSummary("Login")
        .WithDescription("Login to a User Account. Requires Username and Password")
        .Produces(200);

        group.MapPost("/logout", async (IAuthService auth, HttpContext context) =>
        {
           await auth.LogoutUser(context);
           return Results.Ok(new { message = "Logged out" });   
        })
        .AllowAnonymous()
        .WithSummary("Logout")
        .WithDescription("Logout a User Account. Wipes the GUID Cookie")
        .Produces(200);

        group.MapPost("/resetPassword", async (ResetPassword req, IAuthService auth, HttpContext context) =>
        {
            if (!context.Request.Cookies.TryGetValue("refreshToken", out var Guid))
            {
                return Results.Unauthorized(); // no token exists, user needs to log back in
            };
            try {
                var token = await auth.ResetPassword(req, context);
                return Results.Ok(new {message = "Password Updated Successfully", token = token});
            } catch (InvalidDataException ex) {
                return Results.BadRequest(new {message = ex.Message}); 
            };
        })
        .RequireAuthorization()
        .WithSummary("Reset Password")
        .WithDescription("Reset Password Without Old Password.")
        .Produces(200);

        group.MapPost("/changePassword", async (ChangePassword req, IAuthService auth, HttpContext context) =>
        {
            if (!context.Request.Cookies.TryGetValue("refreshToken", out var Guid))
            {
                return Results.Unauthorized(); // no token exists, user needs to log back in
            };
            try {
                await auth.ChangePassword(req, context); 
                return Results.Ok(new {message = "Password Updated Successfully"});
            } catch (InvalidDataException ex) {
                return Results.BadRequest(new {message = ex.Message}); 
            };
        })
        .RequireAuthorization()
        .WithSummary("Change User Password")
        .WithDescription("Change a Users Password. Requires a Valid JWT Token")
        .Produces(200);


        return app;
    }  
}