using BookStore.Api.Data;
using BookStore.Api.Models.Books;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Services.Books;

public class BookServiceDb(BookStoreDbContext db) : IBookService
{
    private readonly BookStoreDbContext _db = db;

    public async Task<List<Book>> GetAllAsync()
    {
        return await _db.Books.Include(b => b.Author).ToListAsync();
    }

    public async Task<List<Book>> GetFilteredAsync(BookFilter filter)
    {
        var query = _db.Books.AsQueryable();

        if (filter.Author is not null)
            query = query.Where(b => EF.Functions.Like(b.Author.Name, $"%{filter.Author}%"));

        if (filter.Title is not null)
            query = query.Where(b => EF.Functions.Like(b.Title, $"%{filter.Title}%"));

        if (filter.PublishedYear is not null)
            query = query.Where(b => b.PublishedYear == filter.PublishedYear);

        if (filter.IsAvailable is not null)
            query = query.Where(b => b.IsAvailable == filter.IsAvailable);

        return await query.Include(b => b.Author).ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _db.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book> AddAsync(Book book)
    {
        book.Id = Guid.NewGuid();
        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        await _db.Entry(book).Reference(b => b.Author).LoadAsync();
        return book;
    }

    public async Task<Book?> UpdateAsync(Guid id, UpdateBookField field)
    {
        var existing = await _db.Books.FirstOrDefaultAsync(b => b.Id == id);

        if (existing is null)
            return null;

        if (field.Title is not null)
            existing.Title = field.Title;

        if (field.AuthorId is not null)
            existing.AuthorId = field.AuthorId.Value;

        if (field.Price is not null)
            existing.Price = field.Price.Value;

        if (field.PublishedYear is not null)
            existing.PublishedYear = field.PublishedYear.Value;

        if (field.IsAvailable is not null)
            existing.IsAvailable = field.IsAvailable.Value;

        await _db.SaveChangesAsync();

        await _db.Entry(existing).Reference(b => b.Author).LoadAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (existing is null)
            return false;

        _db.Books.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
