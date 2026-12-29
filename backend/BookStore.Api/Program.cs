using BookStore.Api.Data;
using BookStore.Api.Endpoints;
using BookStore.Api.Services.Authors;
using BookStore.Api.Services.Books;
using BookStore.Api.Services.Categories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var databasePath = Path.Combine(
    builder.Environment.ContentRootPath,
    "Data",
    "bookstore.db"
);

builder.Services.AddDbContext<BookStoreDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

// Register services.
builder.Services.AddScoped<IBookService, BookServiceDb>();
builder.Services.AddScoped<IAuthorService, AuthorServiceDb>();
builder.Services.AddScoped<ICategoryService, CategoryServiceDb>();

// Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Initialise database.
await DatabaseInitializer.InitializeAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => "Hello World!");

app.MapBookEndpoints();
app.MapAuthorEndpoints();
app.MapCategoryEndpoints();

app.Run();
