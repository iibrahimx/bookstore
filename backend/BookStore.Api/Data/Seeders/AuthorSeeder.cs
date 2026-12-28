using BookStore.Api.Data;
using BookStore.Api.Models.Authors;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data.Seeders;

public static class AuthorSeeder
{
    public static async Task SeedAsync(BookStoreDbContext db)
    {
        if (await db.Authors.AnyAsync())
            return;

        var authors = new List<Author>
        {
            new() { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Chinua Achebe", Bio = "Nigerian novelist, author of Things Fall Apart." },
            new() { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Chimamanda Ngozi Adichie", Bio = "Nigerian writer, author of Half of a Yellow Sun." },
            new() { Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), Name = "Andrew Hunt", Bio = "Co-author of The Pragmatic Programmer." },
            new() { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), Name = "Robert C. Martin", Bio = "Author of Clean Code, known as Uncle Bob." },
            new() { Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), Name = "Frank Herbert", Bio = "American sci-fi author, author of Dune." }
        };

        await db.Authors.AddRangeAsync(authors);
        await db.SaveChangesAsync();
    }
}
