namespace BookStore.Api.Models.Books;

public class UpdateBookDto
{
    public string? Title { get; set; }
    public Guid? AuthorId { get; set; }
    public decimal? Price { get; set; }
    public int? PublishedYear { get; set; }
    public bool? IsAvailable { get; set; }
    public List<Guid>? CategoryIds { get; set; }
    public Guid? PublisherId { get; set; }
}
