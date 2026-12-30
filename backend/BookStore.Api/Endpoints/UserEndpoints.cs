using BookStore.Api.Models.Users;
using BookStore.Api.Services.Users;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users");

        group.MapGet("/", async (IUserService userService) =>
        {
            var users = await userService.GetAllAsync();
            return Results.Ok(users.Select(ToDto));
        });

        group.MapGet("/{id:guid}", async (Guid id, IUserService userService) =>
        {
            var user = await userService.GetByIdAsync(id);
            return user is null ? Results.NotFound() : Results.Ok(ToDto(user));
        });

        group.MapPost("/", async (CreateUserDto dto, IUserService userService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return Results.BadRequest("Email is required.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name is required.");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
                return Results.BadRequest("Password must be at least 8 characters.");

            var user = new User
            {
                Email = dto.Email.Trim().ToLowerInvariant(),
                Name = dto.Name.Trim(),
                
                PasswordHash = dto.Password
            };

            try
            {
                var created = await userService.AddAsync(user);
                return Results.Created($"/api/users/{created.Id}", ToDto(created));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Email already exists.");
            }
        });

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateUserDto dto,
            IUserService userService) =>
        {
            if (dto.Email is null && dto.Name is null)
                return Results.BadRequest("At least one field must be provided.");

            if (dto.Email is not null && string.IsNullOrWhiteSpace(dto.Email))
                return Results.BadRequest("Email cannot be empty.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name cannot be empty.");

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
        });

        group.MapDelete("/{id:guid}", async (Guid id, IUserService userService) =>
        {
            var deleted = await userService.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }

    private static UserResponseDto ToDto(User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        Name = user.Name,
        CreatedAt = user.CreatedAt
    };
}
