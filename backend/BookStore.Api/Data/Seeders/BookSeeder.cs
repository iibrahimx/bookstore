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

        var books = new List<Book>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Title = "Things Fall Apart",
                // Author = "Chinua Achebe",
                Price = 12.99m,
                PublishedYear = 1958,
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "Half of a Yellow Sun",
                // Author = "Chimamanda Ngozi Adichie",
                Price = 15.50m,
                PublishedYear = 2006,
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Title = "The Pragmatic Programmer",
                // Author = "Andrew Hunt",
                Price = 39.99m,
                PublishedYear = 1999,
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Title = "Clean Code",
                // Author = "Robert C. Martin",
                Price = 34.50m,
                PublishedYear = 2008,
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Title = "Dune",
                // Author = "Frank Herbert",
                Price = 18.00m,
                PublishedYear = 1965,
                IsAvailable = true
            }
        };

        await db.Books.AddRangeAsync(books);
        await db.SaveChangesAsync();
    }
}
