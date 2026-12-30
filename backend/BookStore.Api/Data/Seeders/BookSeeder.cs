using BookStore.Api.Data;
using BookStore.Api.Models.Books;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data.Seeders;

public static class BookSeeder
{
    public static async Task SeedAsync(BookStoreDbContext db)
    {
        if (await db.Books.AnyAsync())
            return;

        // Load categories so we can assign them to books.
        // Categories must have been seeded already (CategorySeeder runs before us).
        var categories = await db.Categories.ToDictionaryAsync(c => c.Name);

        var books = new List<Book>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Title = "Things Fall Apart",
                AuthorId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                PublisherId = Guid.Parse("11111111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Price = 12.99m,
                PublishedYear = 1958,
                IsAvailable = true,
                Categories = [categories["Fiction"], categories["Classic"], categories["African Literature"]]
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "Half of a Yellow Sun",
                AuthorId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                PublisherId = Guid.Parse("22222222-cccc-cccc-cccc-cccccccccccc"),
                Price = 15.50m,
                PublishedYear = 2006,
                IsAvailable = true,
                Categories = [categories["Fiction"], categories["African Literature"]]
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Title = "The Pragmatic Programmer",
                AuthorId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                PublisherId = Guid.Parse("33333333-dddd-dddd-dddd-dddddddddddd"),
                Price = 39.99m,
                PublishedYear = 1999,
                IsAvailable = true,
                Categories = [categories["Programming"]]
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Title = "Clean Code",
                AuthorId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                PublisherId = Guid.Parse("44444444-eeee-eeee-eeee-eeeeeeeeeeee"),
                Price = 34.50m,
                PublishedYear = 2008,
                IsAvailable = true,
                Categories = [categories["Programming"]]
            },
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Title = "Dune",
                AuthorId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                PublisherId = Guid.Parse("55555555-ffff-ffff-ffff-ffffffffffff"),
                Price = 18.00m,
                PublishedYear = 1965,
                IsAvailable = true,
                Categories = [categories["Science Fiction"], categories["Classic"]]
            }
        };

        await db.Books.AddRangeAsync(books);
        await db.SaveChangesAsync();
    }
}
