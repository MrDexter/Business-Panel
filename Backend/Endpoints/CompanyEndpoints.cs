using BusinessPanel.Models;
using BusinessPanel.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace BusinessPanel.Endpoints;

public static class CompanyManagementEndpoints
{
    public static IEndpointRouteBuilder MapCompanyManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/company").WithTags("Company Management");

        group.MapPost("/register", async (RegisterCompanyRequest request, ICompanyService service) =>
            await service.RegisterCompanyAsync(request)
        )
        .WithName("RegisterCompany")
        .WithTags("Company Management")
        .WithSummary("Register a new company and owner account")
        .AllowAnonymous()
        .RequireRateLimiting("authentication");

        group.MapPost("/deleteUser", async (string id, HttpContext context, ICompanyService company) =>
        {
            try {
                await company.DeleteCompany(id, context);
                return Results.Ok(new {message = $"Account with ID ${id}. Successfully Deleted"});
            } catch (InvalidDataException ex) {
                return Results.NotFound(new {message = ex.Message}); 
            }; 
        })
        .RequireAuthorization("SeniorStaff")
        .WithSummary("Delete a User")
        .WithDescription("Delete a User. Requires a Valid JWT Token")
        .Produces(200);


        return app;
    }  
}