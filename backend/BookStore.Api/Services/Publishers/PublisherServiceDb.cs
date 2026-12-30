using BookStore.Api.Data;
using BookStore.Api.Models.Publishers;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Services.Publishers;

public class PublisherServiceDb : IPublisherService
{
    private readonly BookStoreDbContext _db;

    public PublisherServiceDb(BookStoreDbContext db)
    {
        _db = db;
    }

    public async Task<List<Publisher>> GetAllAsync()
    {
        return await _db.Publishers
            .Include(p => p.Books)
                .ThenInclude(b => b.Author)
            .Include(p => p.Books)
                .ThenInclude(b => b.Categories)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<Publisher?> GetByIdAsync(Guid id)
    {
        return await _db.Publishers
            .Include(p => p.Books)
                .ThenInclude(b => b.Author)
            .Include(p => p.Books)
                .ThenInclude(b => b.Categories)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Publisher> AddAsync(Publisher publisher)
    {
        publisher.Id = Guid.NewGuid();
        _db.Publishers.Add(publisher);
        await _db.SaveChangesAsync();
        return publisher;
    }

    public async Task<Publisher?> UpdateAsync(Guid id, UpdatePublisherField field)
    {
        var existing = await _db.Publishers.FirstOrDefaultAsync(p => p.Id == id);
        if (existing is null)
            return null;

        if (field.Name is not null)
            existing.Name = field.Name;

        if (field.Address is not null)
            existing.Address = field.Address;

        await _db.SaveChangesAsync();

        // Load Books and their navigations in one query.
        await _db.Entry(existing)
            .Collection(p => p.Books)
            .Query()
            .Include(b => b.Author)
            .Include(b => b.Categories)
            .LoadAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.Publishers.FirstOrDefaultAsync(p => p.Id == id);
        if (existing is null)
            return false;

        _db.Publishers.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
