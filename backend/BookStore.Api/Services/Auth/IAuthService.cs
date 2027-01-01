
using BookStore.Api.Models.Auth;
using BookStore.Api.Models.Users;

namespace BookStore.Api.Services.Auth;

public interface IAuthService
{
    Task<TokenPair?> LoginAsync(string emailOrUsername, string password);

    Task<TokenPair> CreateSessionAsync(User user);

    Task<TokenPair?> RefreshAsync(string rawRefreshToken);

    Task<bool> LogoutAsync(string rawRefreshToken);
}
