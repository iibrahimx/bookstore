using BookStore.Api.Extensions;
using BookStore.Api.Models.Books;
using BookStore.Api.Models.Categories;
using BookStore.Api.Services.Books;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/books")
            .WithTags("Books");;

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
                return Results.Ok(all.Select(ToDto));
            }

            var filter = new BookFilter
            {
                Author = author,
                Title = title,
                PublishedYear = year,
                IsAvailable = available
            };
            var filtered = await bookService.GetFilteredAsync(filter);
            return Results.Ok(filtered.Select(ToDto));
        })
            .WithSummary("List books")
            .WithDescription("Returns all books. Optional query parameters: author, title, year, available for filtering.");

        group.MapGet("/{id:guid}", async (Guid id, IBookService bookService) =>
        {
            var book = await bookService.GetByIdAsync(id);
            return book is null ? ApiResults.NotFound() : Results.Ok(ToDto(book));
        })
            .WithSummary("Get a book by ID")
            .WithDescription("Returns a single book with its author, categories, and publisher. Returns 404 if not found.");

        group.MapPost("/", async (CreateBookDto dto, IBookService bookService) =>
        {
            var book = new Book
            {
                Title = dto.Title,
                AuthorId = dto.AuthorId,
                Price = dto.Price,
                PublishedYear = dto.PublishedYear,
                IsAvailable = dto.IsAvailable,
                Categories = dto.CategoryIds
                    .Select(cid => new Category { Id = cid })
                    .ToList(),
                PublisherId = dto.PublisherId,
            };

            try
            {
                var created = await bookService.AddAsync(book);
                return Results.Created($"/api/books/{created.Id}", ToDto(created));
            }
            catch (DbUpdateException)
            {
                return ApiResults.BadRequest($"Author {dto.AuthorId} does not exist.");
            }
            catch (InvalidOperationException ex)
            {
                return ApiResults.BadRequest(ex.Message);
            }
        })
            .WithSummary("Create a book")
            .WithDescription("Creates a new book. Requires title and authorId. Optional: publisherId, categoryIds.");

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateBookDto dto,
            IBookService bookService) =>
        {
            if (dto.Title is null &&
                dto.AuthorId is null &&
                dto.Price is null &&
                dto.PublishedYear is null &&
                dto.IsAvailable is null &&
                dto.CategoryIds is null &&
                dto.PublisherId is null)
            {
                return ApiResults.BadRequest("At least one field must be provided.");
            }

            if (dto.Title is not null && string.IsNullOrWhiteSpace(dto.Title))
                return ApiResults.BadRequest("Title cannot be empty.");

            if (dto.AuthorId is not null && dto.AuthorId == Guid.Empty)
                return ApiResults.BadRequest("AuthorId cannot be an empty GUID.");

            var field = new UpdateBookField(
                dto.Title,
                dto.AuthorId,
                dto.Price,
                dto.PublishedYear,
                dto.IsAvailable,
                dto.CategoryIds,
                dto.PublisherId
            );

            try
            {
                var updated = await bookService.UpdateAsync(id, field);
                return updated is null ? ApiResults.NotFound() : Results.Ok(ToDto(updated));
            }
            catch (DbUpdateException)
            {
                return ApiResults.BadRequest($"Author {dto.AuthorId} does not exist.");
            }
            catch (InvalidOperationException ex)
            {
                return ApiResults.BadRequest(ex.Message);
            }
        })
            .WithSummary("Update a book (partial)")
            .WithDescription("Partially updates a book. Send only the fields you want to change. Returns the updated book.");

        group.MapDelete("/{id:guid}", async (Guid id, IBookService bookService) =>
        {
            var deleted = await bookService.DeleteAsync(id);
            return deleted ? Results.NoContent() : ApiResults.NotFound();
        })
            .WithSummary("Delete a book")
            .WithDescription("Deletes a book. Returns 204 on success or 404 if not found.");
    }

    // Maps a Book entity to its API response shape — flattens Author to just a name.
    private static BookResponseDto ToDto(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Price = book.Price,
        PublishedYear = book.PublishedYear,
        IsAvailable = book.IsAvailable,
        AuthorId = book.AuthorId,
        AuthorName = book.Author?.Name ?? string.Empty,
        CategoryNames = book.Categories.Select(c => c.Name).ToList(),
        PublisherId = book.PublisherId,
        PublisherName = book.Publisher?.Name
    };
}
