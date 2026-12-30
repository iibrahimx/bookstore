using BookStore.Api.Data;
using BookStore.Api.Endpoints;
using BookStore.Api.Services.Authors;
using BookStore.Api.Services.Books;
using BookStore.Api.Services.Categories;
using BookStore.Api.Services.Publishers;
using BookStore.Api.Services.Users;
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
builder.Services.AddScoped<IPublisherService, PublisherServiceDb>();
builder.Services.AddScoped<IUserService, UserServiceDb>();

// Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "BookStore API",
        Version = "v1",
        Description = "RESTful API for bookstore catalog management and operations."
    });
});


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
app.MapPublisherEndpoints();
app.MapUserEndpoints();

app.Run();
