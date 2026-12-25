namespace BookStore.Api.Services.Books;

public record UpdateBookField(
    string? Title,
    string? Author,
    decimal? Price,
    int? PublishedYear,
    bool? IsAvailable
);
