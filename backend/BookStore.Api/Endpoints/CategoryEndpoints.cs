using BookStore.Api.Models.Books;
using BookStore.Api.Models.Categories;
using BookStore.Api.Services.Categories;

namespace BookStore.Api.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories");

        group.MapGet("/", async (ICategoryService categoryService) =>
        {
            var categories = await categoryService.GetAllAsync();
            return Results.Ok(categories.Select(ToDto));
        });

        group.MapGet("/{id:guid}", async (Guid id, ICategoryService categoryService) =>
        {
            var category = await categoryService.GetByIdAsync(id);
            return category is null ? Results.NotFound() : Results.Ok(ToDto(category));
        });

        group.MapPost("/", async (CreateCategoryDto dto, ICategoryService categoryService) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name is required.");

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description
            };

            var created = await categoryService.AddAsync(category);
            return Results.Created($"/api/categories/{created.Id}", ToDto(created));
        });

        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateCategoryDto dto,
            ICategoryService categoryService) =>
        {
            if (dto.Name is null && dto.Description is null)
                return Results.BadRequest("At least one field must be provided.");

            if (dto.Name is not null && string.IsNullOrWhiteSpace(dto.Name))
                return Results.BadRequest("Name cannot be empty.");

            var field = new UpdateCategoryField(
                dto.Name?.Trim(),
                dto.Description
            );

            var updated = await categoryService.UpdateAsync(id, field);
            return updated is null ? Results.NotFound() : Results.Ok(ToDto(updated));
        });

        group.MapDelete("/{id:guid}", async (Guid id, ICategoryService categoryService) =>
        {
            var deleted = await categoryService.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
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
