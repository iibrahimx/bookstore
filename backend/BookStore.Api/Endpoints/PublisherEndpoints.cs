using BookStore.Api.Extensions;
using BookStore.Api.Models.Books;
using BookStore.Api.Models.Publishers;
using BookStore.Api.Services.Publishers;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class PublisherEndpoints
{
    public static void MapPublisherEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/publishers")
            .WithTags("Publishers");

        group.MapGet("/", async (IPublisherService publisherService) =>
        {
            var publishers = await publisherService.GetAllAsync();
            return Results.Ok(publishers.Select(ToDto));
        })
            .WithSummary("List publishers")
            .WithDescription("Returns all publishers with their books.");

        group.MapGet("/{id:guid}", async (Guid id, IPublisherService publisherService) =>
        {
            var publisher = await publisherService.GetByIdAsync(id);
            return publisher is null ? ApiResults.NotFound() : Results.Ok(ToDto(publisher));
        })
            .WithSummary("Get a publisher by ID")
            .WithDescription("Returns a single publisher with its books.");

        group.MapPost("/", async (CreatePublisherDto dto, IPublisherService publisherService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name is required.");

            var publisher = new Publisher
            {
                Name = dto.Name.Trim(),
                Address = dto.Address
            };

            var created = await publisherService.AddAsync(publisher);
            return Results.Created($"/api/publishers/{created.Id}", ToDto(created));
        })
            .WithSummary("Create a publisher")
            .WithDescription("Creates a new publisher. Requires name.");

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdatePublisherDto dto,
            IPublisherService publisherService) =>
        {
            if (dto.Name is null && dto.Address is null)
                return ApiResults.BadRequest("At least one field must be provided.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name cannot be empty.");

            var field = new UpdatePublisherField(
                dto.Name?.Trim(),
                dto.Address
            );

            var updated = await publisherService.UpdateAsync(id, field);
            return updated is null ? ApiResults.NotFound() : Results.Ok(ToDto(updated));
        })
            .WithSummary("Update a publisher (partial)")
            .WithDescription("Partially updates a publisher. Send only fields to change.");

        group.MapDelete("/{id:guid}", async (Guid id, IPublisherService publisherService) =>
        {
            try
            {
                var deleted = await publisherService.DeleteAsync(id);
                return deleted ? Results.NoContent() : ApiResults.NotFound();
            }
            catch (DbUpdateException)
            {
                return ApiResults.Conflict(
                    "Cannot delete publisher because they have associated books.");
            }
        })
            .WithSummary("Delete a publisher")
            .WithDescription("Deletes a publisher. Returns 409 if they have associated books.");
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
