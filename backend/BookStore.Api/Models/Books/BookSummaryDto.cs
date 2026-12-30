namespace BookStore.Api.Models.Books;

// Minimal book shape used inside AuthorResponseDto and CategoryResponseDto.
public class BookSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public bool IsAvailable { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public List<string> CategoryNames { get; set; } = [];
}
