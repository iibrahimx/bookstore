using BookStore.Api.Models.Books;

namespace BookStore.Api.Models.Publishers;

public class Publisher
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public List<Book> Books { get; set; } = [];
}
