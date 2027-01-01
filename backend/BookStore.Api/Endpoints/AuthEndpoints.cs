
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.RegularExpressions;
using BookStore.Api.Extensions;
using BookStore.Api.Models.Auth;
using BookStore.Api.Models.Users;
using BookStore.Api.Services.Auth;
using BookStore.Api.Services.Users;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Auth")
            .RequireRateLimiting("AuthPolicy");

        // REGISTER
        group.MapPost("/register", async (
            CreateUserDto dto,
            IUserService userService,
            IAuthService authService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return ApiResults.BadRequest("Email is required.");

            var email = dto.Email.Trim().ToLowerInvariant();

            if (!new EmailAddressAttribute().IsValid(email))
                return ApiResults.BadRequest("A valid email is required.");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return ApiResults.BadRequest("Username is required.");

            var username = dto.Username.Trim().ToLowerInvariant();

            if (!Regex.IsMatch(username, "^[a-zA-Z0-9_]{3,20}$"))
            {
                return ApiResults.BadRequest(
                    "Username must be 3-20 characters: letters, digits, underscore only.");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name is required.");

            var name = dto.Name.Trim();

            var passwordError = PasswordValidator.Validate(dto.Password);

            if (passwordError is not null)
                return ApiResults.BadRequest(passwordError);

            var user = new User
            {
                Email = email,
                Username = username,
                Name = name
            };

            User createdUser;

            try
            {
                createdUser = await userService.AddAsync(
                    user,
                    dto.Password);
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqliteException sqlite &&
                      (sqlite.SqliteExtendedErrorCode == 2067 ||
                       sqlite.SqliteExtendedErrorCode == 1555))
            {
                return ApiResults.Conflict(
                    "An account with that email or username already exists.");
            }

            var tokens = await authService.CreateSessionAsync(createdUser);

            return Results.Created(
                $"/api/users/{createdUser.Id}",
                tokens);
        })
            .WithSummary("Register a new user")
            .WithDescription(
                "Creates a user account and returns an access and refresh token pair.");

        // LOGIN
        group.MapPost("/login", async (
            LoginDto dto,
            IAuthService authService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.EmailOrUsername))
                return ApiResults.BadRequest("Email or username is required.");

            if (string.IsNullOrEmpty(dto.Password))
                return ApiResults.BadRequest("Password is required.");

            var tokens = await authService.LoginAsync(
                dto.EmailOrUsername,
                dto.Password);

            return tokens is null
                ? ApiResults.Unauthorized("Invalid credentials.")
                : Results.Ok(tokens);
        })
            .WithSummary("Log in")
            .WithDescription(
                "Authenticates a user using their email or username and password.");

        // REFRESH
        group.MapPost("/refresh", async (
            RefreshRequestDto dto,
            IAuthService authService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return ApiResults.BadRequest("Refresh token is required.");

            var tokens = await authService.RefreshAsync(
                dto.RefreshToken);

            return tokens is null
                ? ApiResults.Unauthorized()
                : Results.Ok(tokens);
        })
            .WithSummary("Refresh tokens")
            .WithDescription(
                "Exchanges a valid refresh token for a new token pair.");

        // LOGOUT
        group.MapPost("/logout", async (
            RefreshRequestDto dto,
            IAuthService authService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return ApiResults.BadRequest("Refresh token is required.");

            var loggedOut = await authService.LogoutAsync(
                dto.RefreshToken);

            return loggedOut
                ? Results.NoContent()
                : ApiResults.NotFound();
        })
            .WithSummary("Log out")
            .WithDescription(
                "Revokes the supplied refresh token.");

        // CURRENT USER
        group.MapGet("/me", async (
            ClaimsPrincipal principal,
            IUserService userService) =>
        {
            var userId = principal.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userId, out var id))
                return ApiResults.Unauthorized();

            var user = await userService.GetByIdAsync(id);

            if (user is null)
                return ApiResults.Unauthorized();

            return Results.Ok(new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Username = user.Username,
                Name = user.Name,
                CreatedAt = user.CreatedAt
            });
        })
            .RequireAuthorization()
            .WithSummary("Get current user")
            .WithDescription(
                "Returns the authenticated user's profile.");
    }
}
