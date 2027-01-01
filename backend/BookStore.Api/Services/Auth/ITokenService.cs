
using BookStore.Api.Models.Auth;
using BookStore.Api.Models.Users;

namespace BookStore.Api.Services.Auth;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateAccessToken(User user);

    (RefreshToken Entity, string RawToken) GenerateRefreshToken(Guid userId);

    string HashRefreshToken(string rawToken);
}
