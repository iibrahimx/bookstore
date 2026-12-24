using BookStore.Api.Models.Books;
using BookStore.Api.Services;

namespace BookStore.Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/books");

        group.MapGet("/", async (IBookService bookService) =>
        {
            var books = await bookService.GetAllAsync();
            return Results.Ok(books);
        });

        group.MapGet("/{id:guid}", async (Guid id, IBookService bookService) =>
        {
            var book = await bookService.GetByIdAsync(id);
            return book is null ? Results.NotFound() : Results.Ok(book);
        });

        group.MapPost("/", async (CreateBookDto dto, IBookService bookService) =>
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Price = dto.Price,
                PublishedYear = dto.PublishedYear,
                IsAvailable = dto.IsAvailable
            };
            var created = await bookService.AddAsync(book);
            return Results.Created($"/api/books/{created.Id}", created);
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateBookDto dto, IBookService bookService) =>
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Price = dto.Price,
                PublishedYear = dto.PublishedYear,
                IsAvailable = dto.IsAvailable
            };
            var updated = await bookService.UpdateAsync(id, book);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:guid}", async (Guid id, IBookService bookService) =>
        {
            var deleted = await bookService.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
