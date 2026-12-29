using BookStore.Api.Models.Authors;
using BookStore.Api.Models.Books;
using BookStore.Api.Models.Categories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

// Represents the SQLite database. Each DbSet<T> is a table.
public class BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
}
