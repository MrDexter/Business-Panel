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

        group.MapPost("/createCompany", async (string ID, string username, HttpContext context, ICompanyService company) =>
        {
            try {
                var password = await company.CreateCompany(ID, username, false, context);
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