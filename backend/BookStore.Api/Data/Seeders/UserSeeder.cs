using BookStore.Api.Data;
using BookStore.Api.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data.Seeders;

public static class UserSeeder
{
    public static async Task SeedAsync(BookStoreDbContext db, IPasswordHasher<User> passwordHasher)
    {
        if (await db.Users.AnyAsync())
            return;

        var user = new User
        {
            Id = Guid.Parse("11111111-cccc-cccc-cccc-cccccccccccc"),
            Email = "admin@bookstore.local",
            Username = "admin",
            Name = "Admin",
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, "Admin@123!");

        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
