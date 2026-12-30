using BookStore.Api.Data;
using BookStore.Api.Models.Publishers;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data.Seeders;

public static class PublisherSeeder
{
    public static async Task SeedAsync(BookStoreDbContext db)
    {
        if (await db.Publishers.AnyAsync())
            return;

        var publishers = new List<Publisher>
        {
            new() { Id = Guid.Parse("11111111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Heinemann", Address = "London, UK" },
            new() { Id = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Kachifo Limited", Address = "Lagos, Nigeria" },
            new() { Id = Guid.Parse("33333333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Addison-Wesley", Address = "Boston, USA" },
            new() { Id = Guid.Parse("44444444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Prentice Hall", Address = "Upper Saddle River, NJ, USA" },
            new() { Id = Guid.Parse("55555555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Chilton Books", Address = "Philadelphia, USA" }
        };

        await db.Publishers.AddRangeAsync(publishers);
        await db.SaveChangesAsync();
    }
}
