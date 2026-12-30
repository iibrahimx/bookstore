using BookStore.Api.Models.Books;
using BookStore.Api.Models.Publishers;
using BookStore.Api.Services.Publishers;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class PublisherEndpoints
{
    public static void MapPublisherEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/publishers");

        group.MapGet("/", async (IPublisherService publisherService) =>
        {
            var publishers = await publisherService.GetAllAsync();
            return Results.Ok(publishers.Select(ToDto));
        });

        group.MapGet("/{id:guid}", async (Guid id, IPublisherService publisherService) =>
        {
            var publisher = await publisherService.GetByIdAsync(id);
            return publisher is null ? Results.NotFound() : Results.Ok(ToDto(publisher));
        });

        group.MapPost("/", async (CreatePublisherDto dto, IPublisherService publisherService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name is required.");

            var publisher = new Publisher
            {
                Name = dto.Name.Trim(),
                Address = dto.Address
            };

            var created = await publisherService.AddAsync(publisher);
            return Results.Created($"/api/publishers/{created.Id}", ToDto(created));
        });

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdatePublisherDto dto,
            IPublisherService publisherService) =>
        {
            if (dto.Name is null && dto.Address is null)
                return Results.BadRequest("At least one field must be provided.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name cannot be empty.");

            var field = new UpdatePublisherField(
                dto.Name?.Trim(),
                dto.Address
            );

            var updated = await publisherService.UpdateAsync(id, field);
            return updated is null ? Results.NotFound() : Results.Ok(ToDto(updated));
        });

        group.MapDelete("/{id:guid}", async (Guid id, IPublisherService publisherService) =>
        {
            try
            {
                var deleted = await publisherService.DeleteAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(
                    "Cannot delete publisher because they have associated books.");
            }
        });
    }

    private static PublisherResponseDto ToDto(Publisher publisher) => new()
    {
        Id = publisher.Id,
        Name = publisher.Name,
        Address = publisher.Address,
        Books = publisher.Books.Select(b => new BookSummaryDto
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
