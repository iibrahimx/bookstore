using BookStore.Api.Models.Books;
using BookStore.Api.Services.Books;

namespace BookStore.Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/books");

        group.MapGet("/", async (
            string? author,
            string? title,
            int? year,
            bool? available,
            IBookService bookService) =>
        {
            var hasFilter = author is not null || title is not null || year is not null || available is not null;

            if (!hasFilter)
            {
                var all = await bookService.GetAllAsync();
                return Results.Ok(all);
            }

            var filter = new BookFilter
            {
                Author = author,
                Title = title,
                PublishedYear = year,
                IsAvailable = available
            };
            var filtered = await bookService.GetFilteredAsync(filter);
            return Results.Ok(filtered);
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
                // Author = dto.Author,
                Price = dto.Price,
                PublishedYear = dto.PublishedYear,
                IsAvailable = dto.IsAvailable
            };
            var created = await bookService.AddAsync(book);
            return Results.Created($"/api/books/{created.Id}", created);
        });

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateBookDto dto,
            IBookService bookService) =>
        {
            if (dto.Title is null &&
                dto.Author is null &&
                dto.Price is null &&
                dto.PublishedYear is null &&
                dto.IsAvailable is null)
            {
                return Results.BadRequest("At least one field must be provided.");
            }

            if (dto.Title is not null && string.IsNullOrWhiteSpace(dto.Title))
                return Results.BadRequest("Title cannot be empty.");

            if (dto.Author is not null && string.IsNullOrWhiteSpace(dto.Author))
                return Results.BadRequest("Author cannot be empty.");

            var field = new UpdateBookField(
                dto.Title,
                dto.Author,
                dto.Price,
                dto.PublishedYear,
                dto.IsAvailable
            );

            var updated = await bookService.UpdateAsync(id, field);

            return updated is not null
                ? Results.Ok(updated)
                : Results.NotFound();
        });

        group.MapDelete("/{id:guid}", async (Guid id, IBookService bookService) =>
        {
            var deleted = await bookService.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
