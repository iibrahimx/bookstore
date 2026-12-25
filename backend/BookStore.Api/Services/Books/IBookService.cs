using BookStore.Api.Models.Books;

namespace BookStore.Api.Services.Books;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<List<Book>> GetFilteredAsync(BookFilter filter);
    Task<Book?> GetByIdAsync(Guid id);
    Task<Book> AddAsync(Book book);
    Task<Book?> UpdateAsync(Guid id, UpdateBookField field);
    Task<bool> DeleteAsync(Guid id);
}
