using BookStore.Api.Data;
using BookStore.Api.Models.Categories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data.Seeders;

public static class CategorySeeder
{
    public static async Task SeedAsync(BookStoreDbContext db)
    {
        if (await db.Categories.AnyAsync())
            return;

        var categories = new List<Category>
        {
            new() { Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Fiction", Description = "Novels and literary fiction" },
            new() { Id = Guid.Parse("22222222-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Classic", Description = "Timeless works of literature" },
            new() { Id = Guid.Parse("33333333-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Science Fiction", Description = "Speculative futures and technology" },
            new() { Id = Guid.Parse("44444444-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "African Literature", Description = "Literary works from African authors" },
            new() { Id = Guid.Parse("55555555-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Programming", Description = "Books about writing software" }
        };

        await db.Categories.AddRangeAsync(categories);
        await db.SaveChangesAsync();
    }
}
