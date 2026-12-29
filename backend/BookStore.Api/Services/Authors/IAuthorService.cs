namespace BookStore.Api.Services.Authors;

using BookStore.Api.Models.Authors;

public interface IAuthorService
{
    Task<List<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(Guid id);
    Task<Author> AddAsync(Author author);
    Task<Author?> UpdateAsync(Guid id, UpdateAuthorField field);
    Task<bool> DeleteAsync(Guid id);
}
