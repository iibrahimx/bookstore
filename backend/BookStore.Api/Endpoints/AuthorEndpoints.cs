using BookStore.Api.Models.Authors;
using BookStore.Api.Models.Books;
using BookStore.Api.Services.Authors;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class AuthorEndpoints
{
    public static void MapAuthorEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/authors");

        group.MapGet("/", async (IAuthorService authorService) =>
        {
            var authors = await authorService.GetAllAsync();
            return Results.Ok(authors.Select(ToDto));
        });

        group.MapGet("/{id:guid}", async (Guid id, IAuthorService authorService) =>
        {
            var author = await authorService.GetByIdAsync(id);
            return author is null ? Results.NotFound() : Results.Ok(ToDto(author));
        });

        group.MapPost("/", async (CreateAuthorDto dto, IAuthorService authorService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name is required.");

            var author = new Author
            {
                Name = dto.Name.Trim(),
                Bio = dto.Bio
            };

            var created = await authorService.AddAsync(author);
            return Results.Created($"/api/authors/{created.Id}", ToDto(created));
        });

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateAuthorDto dto,
            IAuthorService authorService) =>
        {
            if (dto.Name is null && dto.Bio is null)
                return Results.BadRequest("At least one field must be provided.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name cannot be empty.");

            var field = new UpdateAuthorField(
                dto.Name?.Trim(),
                dto.Bio
            );

            var updated = await authorService.UpdateAsync(id, field);
            return updated is null ? Results.NotFound() : Results.Ok(ToDto(updated));
        });

        group.MapDelete("/{id:guid}", async (Guid id, IAuthorService authorService) =>
        {
            try
            {
                var deleted = await authorService.DeleteAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(
                    "Cannot delete author because they have associated books.");
            }
        });
    }

    private static AuthorResponseDto ToDto(Author author) => new()
    {
        Id = author.Id,
        Name = author.Name,
        Bio = author.Bio,
        Books = author.Books.Select(b => new BookSummaryDto
        {
            Id = b.Id,
            Title = b.Title,
            Price = b.Price,
            PublishedYear = b.PublishedYear,
            IsAvailable = b.IsAvailable,
            AuthorName = b.Author?.Name ?? string.Empty,
            CategoryNames = b.Categories.Select(c => c.Name).ToList()
        }).ToList()
    };
}
