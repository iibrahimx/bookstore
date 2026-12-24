using BookStore.Api.Models.Books;

namespace BookStore.Api.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(Guid id);
    Task<Book> AddAsync(Book book);
    Task<bool> UpdateAsync(Guid id, Book book);
    Task<bool> DeleteAsync(Guid id);
}
