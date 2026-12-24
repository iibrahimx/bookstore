namespace BookStore.Api.Models.Books;

public class BookFilter
{
    public string? Author { get; set; }
    public string? Title { get; set; }
    public int? PublishedYear { get; set; }
    public bool? IsAvailable { get; set; }
}
