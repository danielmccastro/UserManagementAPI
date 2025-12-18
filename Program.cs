using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//
// Step 1: Error handling middleware
//
app.Use(async (context, next) =>
{
    try
    {
        await next.Invoke();
    }
    catch (Exception ex)
    {
        var logger = app.Logger;
        logger.LogError(ex, "Unhandled exception captured by middleware.");

        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var errorResponse = new { error = "Internal server error." };
        var json = JsonSerializer.Serialize(errorResponse);
        await context.Response.WriteAsync(json);
    }
});

//
// Step 2: Authentication middleware
//
app.Use(async (context, next) =>
{
    if (!context.Request.Headers.TryGetValue("Authorization", out var token))
    {
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = "Token not provided." }));
        return;
    }

    // Simple validation (replace with JWT validation in production)
    var isValidToken = token.ToString() == "Bearer my-secret-token";

    if (!isValidToken)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = "Invalid or expired token." }));
        return;
    }

    await next.Invoke();
});

//
// Step 3: Logging middleware
//
app.Use(async (context, next) =>
{
    await next.Invoke();

    var logger = app.Logger;
    var method = context.Request.Method;
    var path = context.Request.Path;
    var statusCode = context.Response.StatusCode;

    logger.LogInformation("Method: {Method}, Path: {Path}, Status: {StatusCode}",
        method, path, statusCode);
});

//
// API routes
//
var users = new List<User>
{
    new User { Id = 1, Name = "Daniel", Email = "daniel@email.com" },
    new User { Id = 2, Name = "Maria", Email = "maria@email.com" }
};

app.MapGet("/api/users", () => Results.Ok(users));

app.MapGet("/api/users/{id}", (int id) =>
{
    if (id <= 0)
        return Results.BadRequest(new { error = "Invalid Id." });

    var user = users.FirstOrDefault(u => u.Id == id);
    return user is not null ? Results.Ok(user) : Results.NotFound(new { error = "User not found." });
});

app.MapPost("/api/users", (User newUser) =>
{
    var validationResults = new List<ValidationResult>();
    var context = new ValidationContext(newUser);
    if (!Validator.TryValidateObject(newUser, context, validationResults, true))
    {
        return Results.ValidationProblem(validationResults.ToDictionary(
            v => v.MemberNames.FirstOrDefault() ?? "",
            v => new[] { v.ErrorMessage ?? "" }));
    }

    newUser.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
    users.Add(newUser);
    return Results.Created($"/api/users/{newUser.Id}", newUser);
});

app.MapPut("/api/users/{id}", (int id, User updatedUser) =>
{
    if (id <= 0)
        return Results.BadRequest(new { error = "Invalid Id." });

    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null)
        return Results.NotFound(new { error = "User not found." });

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;

    return Results.Ok(user);
});

app.MapDelete("/api/users/{id}", (int id) =>
{
    if (id <= 0)
        return Results.BadRequest(new { error = "Invalid Id." });

    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null)
        return Results.NotFound(new { error = "User not found." });

    users.Remove(user);
    return Results.NoContent();
});

app.Run();

//
// User model with validation
//
public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MinLength(3, ErrorMessage = "Name must have at least 3 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email.")]
    public string Email { get; set; } = string.Empty;
}
