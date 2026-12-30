using BookStore.Api.Data;
using BookStore.Api.Models.Categories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Services.Categories;

public class CategoryServiceDb(BookStoreDbContext db) : ICategoryService
{
    private readonly BookStoreDbContext _db = db;

    public async Task<List<Category>> GetAllAsync()
    {
        return await _db.Categories
            .Include(c => c.Books)
                .ThenInclude(b => b.Author)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _db.Categories
            .Include(c => c.Books)
                .ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> AddAsync(Category category)
    {
        category.Id = Guid.NewGuid();
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task<Category?> UpdateAsync(Guid id, UpdateCategoryField field)
    {
        var existing = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (existing is null)
            return null;

        if (field.Name is not null)
            existing.Name = field.Name;

        if (field.Description is not null)
            existing.Description = field.Description;

        await _db.SaveChangesAsync();

        // Load Books so the response DTO can include them.
        await _db.Entry(existing).Collection(c => c.Books).LoadAsync();
        // foreach (var book in existing.Books)
        // {
        //     await _db.Entry(book).Reference(b => b.Author).LoadAsync();
        //     await _db.Entry(book).Collection(b => b.Categories).LoadAsync();
        // }
        await _db.Entry(existing)
            .Collection(c => c.Books)
            .Query()
            .Include(b => b.Author)
            .LoadAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (existing is null)
            return false;

        _db.Categories.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
