using BookStore.Api.Data.Seeders;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<BookStoreDbContext>();

        // Ensure the database schema is up to date.
        await db.Database.MigrateAsync();

        // Seed authors first, then books (FK dependency).
        await AuthorSeeder.SeedAsync(db);
        await PublisherSeeder.SeedAsync(db);
        await CategorySeeder.SeedAsync(db);
        await BookSeeder.SeedAsync(db);
        await UserSeeder.SeedAsync(db);
    }
}
