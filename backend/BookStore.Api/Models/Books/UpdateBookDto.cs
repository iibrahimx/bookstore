namespace BookStore.Api.Models.Books;

public class UpdateBookDto
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public decimal? Price { get; set; }
    public int? PublishedYear { get; set; }
    public bool? IsAvailable { get; set; }
}
