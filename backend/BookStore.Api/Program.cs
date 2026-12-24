using BookStore.Api.Endpoints;
using BookStore.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBookService>(sp => new BookService("Data/books.json"));

var app = builder.Build();

app.MapGet("/health", () => "Hello World!");

app.MapBookEndpoints();

app.Run();
