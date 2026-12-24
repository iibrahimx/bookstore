using BookStore.Api.Models;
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
            if (book is null)
                return Results.NotFound();
            return Results.Ok(book);
        });

        group.MapPost("/", async (Book book, IBookService bookService) =>
        {
            var created = await bookService.AddAsync(book);
            return Results.Created($"/api/books/{created.Id}", created);
        });

        group.MapPut("/{id:guid}", async (Guid id, Book book, IBookService bookService) =>
        {
            var updated = await bookService.UpdateAsync(id, book);
            if (!updated)
                return Results.NotFound();
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, IBookService bookService) =>
        {
            var deleted = await bookService.DeleteAsync(id);
            if (!deleted)
                return Results.NotFound();
            return Results.NoContent();
        });
    }
}