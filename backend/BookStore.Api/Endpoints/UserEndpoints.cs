using BookStore.Api.Extensions;
using BookStore.Api.Models.Users;
using BookStore.Api.Services.Users;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users");

        group.MapGet("/", async (IUserService userService) =>
        {
            var users = await userService.GetAllAsync();
            return Results.Ok(users.Select(ToDto));
        })
            .WithSummary("List users")
            .WithDescription("Returns all users (without password hashes).");

        group.MapGet("/{id:guid}", async (Guid id, IUserService userService) =>
        {
            var user = await userService.GetByIdAsync(id);
            return user is null ? Results.NotFound() : Results.Ok(ToDto(user));
        })
            .WithSummary("Get a user by ID")
            .WithDescription("Returns a single user (without password hash).");

        group.MapPost("/", async (CreateUserDto dto, IUserService userService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return ApiResults.BadRequest("Email is required.");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return ApiResults.BadRequest("Username is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Username, "^[a-zA-Z0-9_]{3,20}$"))
                return ApiResults.BadRequest("Username must be 3-20 characters: letters, digits, underscore only.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name is required.");

            var passwordError = PasswordValidator.Validate(dto.Password);
            if (passwordError is not null)
                return ApiResults.BadRequest(passwordError);

            var user = new User
            {
                Email = dto.Email.Trim().ToLowerInvariant(),
                Username = dto.Username.Trim().ToLowerInvariant(),
                Name = dto.Name.Trim(),
            };

            try
            {
                var created = await userService.AddAsync(user, dto.Password);
                return Results.Created($"/api/users/{created.Id}", ToDto(created));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Email already exists.");
            }
        })
            .WithSummary("Create a user")
            .WithDescription("Creates a new user with a strong password. Email must be unique.");

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateUserDto dto,
            IUserService userService) =>
        {
            if (dto.Email is null && dto.Name is null)
                return ApiResults.BadRequest("At least one field must be provided.");

            if (dto.Email is not null && string.IsNullOrWhiteSpace(dto.Email))
                return ApiResults.BadRequest("Email cannot be empty.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name cannot be empty.");

            var field = new UpdateUserField(
                dto.Email?.Trim().ToLowerInvariant(),
                dto.Name?.Trim()
            );

            try
            {
                var updated = await userService.UpdateAsync(id, field);
                return updated is null ? Results.NotFound() : Results.Ok(ToDto(updated));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Email already exists.");
            }
        })
            .WithSummary("Update a user (partial)")
            .WithDescription("Partially updates a user. Password changes use a separate endpoint.");

        group.MapDelete("/{id:guid}", async (Guid id, IUserService userService) =>
        {
            var deleted = await userService.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
            .WithSummary("Delete a user")
            .WithDescription("Deletes a user by ID.");
    }

    private static UserResponseDto ToDto(User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        Username = user.Username,
        Name = user.Name,
        CreatedAt = user.CreatedAt
    };
}
