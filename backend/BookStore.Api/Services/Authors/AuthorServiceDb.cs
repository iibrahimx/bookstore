using BookStore.Api.Data;
using BookStore.Api.Models.Authors;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Services.Authors;

public class AuthorServiceDb(BookStoreDbContext db) : IAuthorService
{
    private readonly BookStoreDbContext _db = db;

    public async Task<List<Author>> GetAllAsync()
    {
        return await _db.Authors
            .Include(a => a.Books)
                .ThenInclude(b => b.Categories)
            .ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(Guid id)
    {
        return await _db.Authors
            .Include(a => a.Books)
                .ThenInclude(b => b.Categories)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Author> AddAsync(Author author)
    {
        author.Id = Guid.NewGuid();
        _db.Authors.Add(author);
        await _db.SaveChangesAsync();
        return author;
    }

    public async Task<Author?> UpdateAsync(Guid id, UpdateAuthorField field)
    {
        var existing = await _db.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (existing is null)
            return null;

        if (field.Name is not null)
            existing.Name = field.Name;

        if (field.Bio is not null)
            existing.Bio = field.Bio;

        await _db.SaveChangesAsync();

        // Reload Books so the response DTO can include them.
        await _db.Entry(existing).Collection(a => a.Books).LoadAsync();

        // Then load navigations on each book in the collection:
        // foreach (var book in existing.Books)
        // {
        //     await _db.Entry(book).Reference(b => b.Author).LoadAsync();
        //     await _db.Entry(book).Collection(b => b.Categories).LoadAsync();
        // }
        await _db.Entry(existing)
            .Collection(a => a.Books)
            .Query()
            .Include(b => b.Categories)
            .LoadAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (existing is null)
            return false;

        _db.Authors.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
