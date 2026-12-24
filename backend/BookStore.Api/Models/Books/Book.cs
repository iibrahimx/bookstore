namespace BookStore.Api.Models.Books;

// Represents a book in the store. This is the shape of the data
// our API accepts and returns. It holds no behavior, only data.
public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public bool IsAvailable { get; set; }
}
