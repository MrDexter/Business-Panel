using BusinessPanel.Models;
using BusinessPanel.Services;


namespace BusinessPanel.Endpoints;

public static class UserManagementEndpoints
{
    public static IEndpointRouteBuilder MapUserManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/user").WithTags("User Management");

        group.MapPost("/createUser", async (string ID, string username, HttpContext context, IUserService UserService) =>
        {
            try {
                var password = await UserService.CreateUser(ID, username, context);
                return Results.Ok( new { password = password});
            } catch (ApiException error)
            {
                return Results.Conflict(new { message = error.Message, code = error.Code });
            };
        })
        .RequireAuthorization("Staff")
        .WithSummary("Create a User")
        .WithDescription("Create a User. Requires a Vaid JWT Token")
        .Produces(200);

        group.MapPost("/deleteUser", async (string id, HttpContext context, IUserService UserService) =>
        {
            try {
                await UserService.DeleteUser(id, context);
                return Results.Ok(new {message = $"Account with ID ${id}. Successfully Deleted"});
            } catch (InvalidDataException ex) {
                return Results.NotFound(new {message = ex.Message}); 
            }; 
        })
        .RequireAuthorization("SeniorStaff")
        .WithSummary("Delete a User")
        .WithDescription("Delete a User. Requires a Valid JWT Token")
        .Produces(200);

        group.MapPost("/adminResetPassword", async (string id, HttpContext context, IUserService UserService) =>
        {
            try {
                var password = await UserService.AdminResetPassword(id, context);  
                return Results.Ok(new { password = password});
            } catch (InvalidDataException ex) {
                return Results.NotFound(new {message = ex.Message}); 
            };
        })
        .RequireAuthorization("Staff")
        .WithSummary("Reset Users Password")
        .WithDescription("Reset a Users Password. Requires a Valid JWT Token")
        .Produces(200);

        group.MapPost("/changePermissions", async (string id, IEnumerable<string> permissions, HttpContext context, IUserService UserService) =>
        {
            try {
                await UserService.ChangePermissions(id, permissions, context);
                return Results.Ok(new { message = $"Permissions updated for user with ID {id}" });
            } catch (InvalidDataException ex) {
                return Results.NotFound(new { message = ex.Message });
            }
        })
        .RequireAuthorization("SeniorStaff")
        .WithSummary("Change User Permissions")
        .WithDescription("Change a User's Permissions. Requires a Valid JWT Token")
        .Produces(200);

        return app;
    }  
}