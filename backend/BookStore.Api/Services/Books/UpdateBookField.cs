namespace BookStore.Api.Services.Books;

public record UpdateBookField(
    string? Title,
    Guid? AuthorId,
    decimal? Price,
    int? PublishedYear,
    bool? IsAvailable,
    List<Guid>? CategoryIds,
    Guid? PublisherId
);
