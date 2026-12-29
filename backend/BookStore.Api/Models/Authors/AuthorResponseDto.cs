using BookStore.Api.Models.Books;
namespace BookStore.Api.Models.Authors;

// API response shape for an author.
// Includes books, but each book is flattened, no back-reference to this author.
public class AuthorResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public List<BookSummaryDto> Books { get; set; } = [];
}
