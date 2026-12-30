using BookStore.Api.Data;
using BookStore.Api.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data.Seeders;

public static class UserSeeder
{
    public static async Task SeedAsync(BookStoreDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var user = new User
        {
            Id = Guid.Parse("11111111-cccc-cccc-cccc-cccccccccccc"),
            Email = "admin@bookstore.local",
            Name = "Admin",
            PasswordHash = "PLACEHOLDER-NOT-A-REAL-HASH",
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
