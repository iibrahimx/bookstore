
using BookStore.Api.Data;
using BookStore.Api.Models.Auth;
using BookStore.Api.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BookStore.Api.Services.Auth;

public class AuthService(
    BookStoreDbContext db,
    ITokenService tokenService,
    IPasswordHasher<User> passwordHasher,
    IOptions<JwtOptions> jwtOptions,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<TokenPair?> LoginAsync(
        string emailOrUsername,
        string password)
    {
        var identifier = emailOrUsername.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(user =>
            user.Email == identifier ||
            user.Username == identifier);

        if (user is null)
        {
            logger.LogWarning("Login failed: account not found.");
            return null;
        }

        PasswordVerificationResult verification;

        try
        {
            verification = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);
        }
        catch (FormatException)
        {
            logger.LogError(
                "Corrupted password hash for user {UserId}. Treating as failed login.",
                user.Id);

            return null;
        }

        if (verification == PasswordVerificationResult.Failed)
        {
            logger.LogWarning(
                "Login failed for user {UserId}.",
                user.Id);

            return null;
        }

        // Upgrade an old password hash when required by the hasher.
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(
                user,
                password);

            await db.SaveChangesAsync();
        }

        logger.LogInformation(
            "Login succeeded for user {UserId}.",
            user.Id);

        return await CreateSessionAsync(user);
    }

    public async Task<TokenPair> CreateSessionAsync(User user)
    {
        var (accessToken, accessExpiresAt) =
            tokenService.GenerateAccessToken(user);

        var (refreshEntity, rawRefreshToken) =
            tokenService.GenerateRefreshToken(user.Id);

        db.RefreshTokens.Add(refreshEntity);

        await db.SaveChangesAsync();

        return new TokenPair
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            AccessTokenExpiresAt = accessExpiresAt,
            RefreshTokenExpiresAt = refreshEntity.ExpiresAt
        };
    }

    public async Task<TokenPair?> RefreshAsync(string rawRefreshToken)
    {
        var tokenHash = tokenService.HashRefreshToken(rawRefreshToken);
        var now = DateTime.UtcNow;

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var stored = await db.RefreshTokens
            .Include(token => token.User)
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash);

        if (stored is null)
        {
            await transaction.RollbackAsync();
            return null;
        }

        // A previously revoked token must never be accepted again.
        if (stored.IsRevoked)
        {
            logger.LogWarning(
                "Refresh token reuse detected for user {UserId}.",
                stored.UserId);

            await RevokeAllActiveTokensAsync(stored.UserId, now);

            await transaction.CommitAsync();

            return null;
        }

        if (stored.ExpiresAt <= now)
        {
            await transaction.RollbackAsync();
            return null;
        }

        // Prepare the replacement before revoking the old token.
        var (newEntity, newRawToken) =
            tokenService.GenerateRefreshToken(stored.UserId);

        // Atomically claim the old token for rotation.
        // Only one concurrent request can update this active token.
        var updated = await db.RefreshTokens
            .Where(token =>
                token.Id == stored.Id &&
                token.RevokedAt == null &&
                token.ExpiresAt > now)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(token => token.RevokedAt, now)
                .SetProperty(
                    token => token.ReplacedByTokenId,
                    newEntity.Id));

        if (updated != 1)
        {
            // Another request may have rotated this token first.
            var current = await db.RefreshTokens
                .AsNoTracking()
                .FirstOrDefaultAsync(token => token.Id == stored.Id);

            if (current?.IsRevoked == true)
            {
                await RevokeAllActiveTokensAsync(
                    stored.UserId,
                    now);
            }

            await transaction.CommitAsync();
            return null;
        }

        db.RefreshTokens.Add(newEntity);

        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        var (accessToken, accessExpiresAt) =
            tokenService.GenerateAccessToken(stored.User);

        logger.LogInformation(
            "Refresh succeeded for user {UserId}.",
            stored.UserId);

        return new TokenPair
        {
            AccessToken = accessToken,
            RefreshToken = newRawToken,
            AccessTokenExpiresAt = accessExpiresAt,
            RefreshTokenExpiresAt = newEntity.ExpiresAt
        };
    }

    public async Task<bool> LogoutAsync(string rawRefreshToken)
    {
        var tokenHash = tokenService.HashRefreshToken(rawRefreshToken);

        var stored = await db.RefreshTokens
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash);

        if (stored is null || stored.IsRevoked)
            return false;

        stored.RevokedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        logger.LogInformation(
            "Logout succeeded for user {UserId}.",
            stored.UserId);

        return true;
    }

    private async Task RevokeAllActiveTokensAsync(
        Guid userId,
        DateTime revokedAt)
    {
        await db.RefreshTokens
            .Where(token =>
                token.UserId == userId &&
                token.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    token => token.RevokedAt,
                    revokedAt));
    }
}
