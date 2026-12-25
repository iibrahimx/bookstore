using BookStore.Api.Models.Books;

namespace BookStore.Api.Models.Authors;

public class Author
{
    public Guid Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public string? Bio { get; set; }
    public List<Book> Books { get; set; } = [];
}
