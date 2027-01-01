using BookStore.Api.Models.Users;

namespace BookStore.Api.Services.Users;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<User> AddAsync(User user, string plainPassword);
    Task<User?> UpdateAsync(Guid id, UpdateUserField field);
    Task<bool> DeleteAsync(Guid id);
}
