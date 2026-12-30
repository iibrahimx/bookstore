using BookStore.Api.Models.Authors;
using BookStore.Api.Models.Books;
using BookStore.Api.Models.Categories;
using BookStore.Api.Models.Publishers;
using BookStore.Api.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

// Represents the SQLite database. Each DbSet<T> is a table.
public class BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Author -> Books: restrict delete if books exist.
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Publisher -> Books: restrict delete if books exist.
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Publisher)
            .WithMany(p => p.Books)
            .HasForeignKey(b => b.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }


    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<User> Users => Set<User>();
}
