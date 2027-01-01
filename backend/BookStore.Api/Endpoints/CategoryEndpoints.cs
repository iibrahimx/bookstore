using BookStore.Api.Extensions;
using BookStore.Api.Models.Books;
using BookStore.Api.Models.Categories;
using BookStore.Api.Services.Categories;

namespace BookStore.Api.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories")
            .WithTags("Categories");

        group.MapGet("/", async (ICategoryService categoryService) =>
        {
            var categories = await categoryService.GetAllAsync();
            return Results.Ok(categories.Select(ToDto));
        })
            .WithSummary("List categories")
            .WithDescription("Returns all categories with their books.");

        group.MapGet("/{id:guid}", async (Guid id, ICategoryService categoryService) =>
        {
            var category = await categoryService.GetByIdAsync(id);
            return category is null ? ApiResults.NotFound() : Results.Ok(ToDto(category));
        })
            .WithSummary("Get a category by ID")
            .WithDescription("Returns a single category with its books.");

        group.MapPost("/", async (CreateCategoryDto dto, ICategoryService categoryService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name is required.");

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description
            };

            var created = await categoryService.AddAsync(category);
            return Results.Created($"/api/categories/{created.Id}", ToDto(created));
        })
            .WithSummary("Create a category")
            .WithDescription("Creates a new category. Requires name.");

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateCategoryDto dto,
            ICategoryService categoryService) =>
        {
            if (dto.Name is null && dto.Description is null)
                return ApiResults.BadRequest("At least one field must be provided.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return ApiResults.BadRequest("Name cannot be empty.");

            var field = new UpdateCategoryField(
                dto.Name?.Trim(),
                dto.Description
            );

            var updated = await categoryService.UpdateAsync(id, field);
            return updated is null ? ApiResults.NotFound() : Results.Ok(ToDto(updated));
        })
            .WithSummary("Update a category (partial)")
            .WithDescription("Partially updates a category. Send only fields to change.");

        group.MapDelete("/{id:guid}", async (Guid id, ICategoryService categoryService) =>
        {
            var deleted = await categoryService.DeleteAsync(id);
            return deleted ? Results.NoContent() : ApiResults.NotFound();
        })
            .WithSummary("Delete a category")
            .WithDescription("Deletes a category. Book associations are removed automatically.");
    }

    private static CategoryResponseDto ToDto(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        Books = category.Books.Select(b => new BookSummaryDto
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
