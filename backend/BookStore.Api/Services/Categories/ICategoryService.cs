using BookStore.Api.Models.Categories;

namespace BookStore.Api.Services.Categories;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(Guid id);
    Task<Category> AddAsync(Category category);
    Task<Category?> UpdateAsync(Guid id, UpdateCategoryField field);
    Task<bool> DeleteAsync(Guid id);
}
