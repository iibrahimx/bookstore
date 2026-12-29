using BookStore.Api.Models.Books;

namespace BookStore.Api.Models.Categories;

public class CategoryResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<BookSummaryDto> Books { get; set; } = [];
}
