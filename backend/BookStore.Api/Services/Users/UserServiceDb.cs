using BookStore.Api.Data;
using BookStore.Api.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Services.Users;

public class UserServiceDb(BookStoreDbContext db, IPasswordHasher<User> passwordHasher) : IUserService
{
    private readonly BookStoreDbContext _db = db;
    private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;

    public async Task<List<User>> GetAllAsync()
    {
        return await _db.Users.ToListAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> AddAsync(User user, string plainPassword)
    {
        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;
        user.PasswordHash = _passwordHasher.HashPassword(user, plainPassword);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(Guid id, UpdateUserField field)
    {
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (existing is null)
            return null;

        if (field.Email is not null)
            existing.Email = field.Email;

        if (field.Name is not null)
            existing.Name = field.Name;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (existing is null)
            return false;

        _db.Users.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
