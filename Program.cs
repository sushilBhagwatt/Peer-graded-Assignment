using UserManagementAPI.Models;
using UserManagementAPI.Services;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddSingleton<UserService>();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Global exception handling middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception occurred at {Path}", context.Request.Path);
        
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        
        var errorResponse = new 
        { 
            message = "An unexpected error occurred. Please try again later.",
            detail = app.Environment.IsDevelopment() ? ex.Message : null,
            timestamp = DateTime.UtcNow,
            path = context.Request.Path.ToString()
        };
        
        await context.Response.WriteAsJsonAsync(errorResponse);
    }
});

app.UseHttpsRedirection();

// User Management Endpoints

// GET: Retrieve all users with optional pagination and search
app.MapGet("/api/users", (UserService userService, ILogger<Program> logger, 
    int? page = null, int? pageSize = null, string? search = null) =>
{
    try
    {
        logger.LogInformation("Getting users - Page: {Page}, PageSize: {PageSize}, Search: {Search}", 
            page, pageSize, search);

        // Validate pagination parameters
        if (page.HasValue && page.Value < 1)
        {
            return Results.BadRequest(new { message = "Page number must be greater than 0" });
        }

        if (pageSize.HasValue && (pageSize.Value < 1 || pageSize.Value > 100))
        {
            return Results.BadRequest(new { message = "Page size must be between 1 and 100" });
        }

        IEnumerable<User> users;
        
        // Apply search if provided
        if (!string.IsNullOrWhiteSpace(search))
        {
            users = userService.SearchUsers(search);
        }
        else
        {
            // Apply pagination if provided
            int? skip = page.HasValue && pageSize.HasValue ? (page.Value - 1) * pageSize.Value : null;
            users = userService.GetAllUsers(skip, pageSize);
        }

        var totalCount = userService.GetTotalCount();
        
        var response = new
        {
            data = users,
            totalCount = totalCount,
            page = page,
            pageSize = pageSize,
            totalPages = pageSize.HasValue ? (int)Math.Ceiling(totalCount / (double)pageSize.Value) : 1
        };

        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving users");
        return Results.Problem("Failed to retrieve users", statusCode: 500);
    }
})
.WithName("GetAllUsers")
.WithOpenApi();

// GET: Retrieve a specific user by ID
app.MapGet("/api/users/{id:int}", (int id, UserService userService, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Getting user by ID: {UserId}", id);

        if (id <= 0)
        {
            logger.LogWarning("Invalid user ID requested: {UserId}", id);
            return Results.BadRequest(new { message = "User ID must be a positive integer" });
        }

        var user = userService.GetUserById(id);
        if (user == null)
        {
            logger.LogWarning("User not found with ID: {UserId}", id);
            return Results.NotFound(new { message = $"User with ID {id} not found" });
        }
        
        logger.LogInformation("Successfully retrieved user with ID: {UserId}", id);
        return Results.Ok(user);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
        return Results.Problem($"Failed to retrieve user with ID {id}", statusCode: 500);
    }
})
.WithName("GetUserById")
.WithOpenApi();

// POST: Add a new user
app.MapPost("/api/users", (User user, UserService userService, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Creating new user with email: {Email}", user?.Email);

        // Check for null user
        if (user == null)
        {
            logger.LogWarning("Null user object received in POST request");
            return Results.BadRequest(new { message = "User data is required" });
        }

        // Validate the model using Data Annotations
        var validationContext = new ValidationContext(user);
        var validationResults = new List<ValidationResult>();
        
        if (!Validator.TryValidateObject(user, validationContext, validationResults, true))
        {
            var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
            logger.LogWarning("Validation failed for new user: {Errors}", string.Join(", ", errors));
            return Results.BadRequest(new { message = "Validation failed", errors });
        }

        // Additional business validation
        if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
        {
            logger.LogWarning("Empty name or email provided");
            return Results.BadRequest(new { message = "Name and Email cannot be empty or whitespace" });
        }

        var createdUser = userService.CreateUser(user);
        logger.LogInformation("Successfully created user with ID: {UserId}", createdUser.Id);
        
        return Results.Created($"/api/users/{createdUser.Id}", createdUser);
    }
    catch (InvalidOperationException ex)
    {
        // Handle duplicate email
        logger.LogWarning(ex, "Duplicate email attempted: {Email}", user?.Email);
        return Results.Conflict(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error creating user");
        return Results.Problem("Failed to create user", statusCode: 500);
    }
})
.WithName("CreateUser")
.WithOpenApi();

// PUT: Update an existing user's details
app.MapPut("/api/users/{id:int}", (int id, User updatedUser, UserService userService, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Updating user with ID: {UserId}", id);

        if (id <= 0)
        {
            logger.LogWarning("Invalid user ID for update: {UserId}", id);
            return Results.BadRequest(new { message = "User ID must be a positive integer" });
        }

        // Check for null user
        if (updatedUser == null)
        {
            logger.LogWarning("Null user object received in PUT request for ID: {UserId}", id);
            return Results.BadRequest(new { message = "User data is required" });
        }

        // Validate the model using Data Annotations
        var validationContext = new ValidationContext(updatedUser);
        var validationResults = new List<ValidationResult>();
        
        if (!Validator.TryValidateObject(updatedUser, validationContext, validationResults, true))
        {
            var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
            logger.LogWarning("Validation failed for user {UserId}: {Errors}", id, string.Join(", ", errors));
            return Results.BadRequest(new { message = "Validation failed", errors });
        }

        // Additional business validation
        if (string.IsNullOrWhiteSpace(updatedUser.Name) || string.IsNullOrWhiteSpace(updatedUser.Email))
        {
            logger.LogWarning("Empty name or email provided for user {UserId}", id);
            return Results.BadRequest(new { message = "Name and Email cannot be empty or whitespace" });
        }

        var user = userService.UpdateUser(id, updatedUser);
        if (user == null)
        {
            logger.LogWarning("User not found for update with ID: {UserId}", id);
            return Results.NotFound(new { message = $"User with ID {id} not found" });
        }
        
        logger.LogInformation("Successfully updated user with ID: {UserId}", id);
        return Results.Ok(user);
    }
    catch (InvalidOperationException ex)
    {
        // Handle duplicate email
        logger.LogWarning(ex, "Duplicate email attempted for user {UserId}", id);
        return Results.Conflict(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error updating user with ID: {UserId}", id);
        return Results.Problem($"Failed to update user with ID {id}", statusCode: 500);
    }
})
.WithName("UpdateUser")
.WithOpenApi();

// DELETE: Remove a user by ID
app.MapDelete("/api/users/{id:int}", (int id, UserService userService, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Deleting user with ID: {UserId}", id);

        if (id <= 0)
        {
            logger.LogWarning("Invalid user ID for deletion: {UserId}", id);
            return Results.BadRequest(new { message = "User ID must be a positive integer" });
        }

        var deleted = userService.DeleteUser(id);
        if (!deleted)
        {
            logger.LogWarning("User not found for deletion with ID: {UserId}", id);
            return Results.NotFound(new { message = $"User with ID {id} not found" });
        }
        
        logger.LogInformation("Successfully deleted user with ID: {UserId}", id);
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
        return Results.Problem($"Failed to delete user with ID {id}", statusCode: 500);
    }
})
.WithName("DeleteUser")
.WithOpenApi();

app.Run();
