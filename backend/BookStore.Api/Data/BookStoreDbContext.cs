using BookStore.Api.Models.Auth;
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
        base.OnModelCreating(modelBuilder);

        // A book must have a valid author.
        // An author cannot be deleted while books reference them.
        modelBuilder.Entity<Book>()
            .HasOne(book => book.Author)
            .WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // A book must have a valid publisher.
        // A publisher cannot be deleted while books reference them.
        modelBuilder.Entity<Book>()
            .HasOne(book => book.Publisher)
            .WithMany(publisher => publisher.Books)
            .HasForeignKey(book => book.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Email must be unique.
        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");

        // Username must also be unique.
        modelBuilder.Entity<User>()
            .HasIndex(user => user.Username)
            .IsUnique()
            .HasDatabaseName("IX_Users_Username");

        // Deleting a user also deletes their refresh tokens.
        modelBuilder.Entity<RefreshToken>()
            .HasOne(token => token.User)
            .WithMany()
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }


    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
}
