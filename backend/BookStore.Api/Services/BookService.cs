using System.Text.Json;
using BookStore.Api.Models.Books;

namespace BookStore.Api.Services;

public class BookService : IBookService
{
    private readonly string _dataFilePath;
    private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public BookService(string dataFilePath)
    {
        _dataFilePath = dataFilePath;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        var json = await File.ReadAllTextAsync(_dataFilePath);
        var books = JsonSerializer.Deserialize<List<Book>>(json, _jsonOptions);
        return books ?? new List<Book>();
    }

    public async Task<List<Book>> GetFilteredAsync(BookFilter filter)
    {
        var books = await GetAllAsync();

        if (filter.Author is not null)
            books = books.Where(b => b.Author.Contains(filter.Author, StringComparison.OrdinalIgnoreCase)).ToList();

        if (filter.Title is not null)
            books = books.Where(b => b.Title.Contains(filter.Title, StringComparison.OrdinalIgnoreCase)).ToList();

        if (filter.PublishedYear is not null)
            books = books.Where(b => b.PublishedYear == filter.PublishedYear).ToList();

        if (filter.IsAvailable is not null)
            books = books.Where(b => b.IsAvailable == filter.IsAvailable).ToList();

        return books;
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        var books = await GetAllAsync();
        var book = books.FirstOrDefault(b => b.Id == id);
        return book;
    }

    public async Task<Book> AddAsync(Book book)
    {
        var books = await GetAllAsync();
        book.Id = Guid.NewGuid();
        books.Add(book);

        var json = JsonSerializer.Serialize(books, _jsonOptions);
        await File.WriteAllTextAsync(_dataFilePath, json);
        return book;
    }

    public async Task<bool> UpdateAsync(Guid id, Book book)
    {
        var books = await GetAllAsync();
        var index = books.FindIndex(b => b.Id == id);

        if (index == -1)
            return false;

        if (book.Id != Guid.Empty && book.Id != id)
            return false;

        book.Id = id;
        books[index] = book;

        var json = JsonSerializer.Serialize(books, _jsonOptions);
        await File.WriteAllTextAsync(_dataFilePath, json);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var books = await GetAllAsync();
        var index = books.FindIndex(b => b.Id == id);

        if (index == -1)
            return false;

        books.RemoveAt(index);

        var json = JsonSerializer.Serialize(books, _jsonOptions);
        await File.WriteAllTextAsync(_dataFilePath, json);
        return true;
    }
}
