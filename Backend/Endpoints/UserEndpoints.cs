using BusinessPanel.Models;
using BusinessPanel.Services;


namespace BusinessPanel.Endpoints;

public static class UserManagementEndpoints
{
    public static IEndpointRouteBuilder MapUserManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/user").WithTags("User Management");


        return app;
    }  
}