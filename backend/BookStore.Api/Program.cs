
using BookStore.Api.Data;
using BookStore.Api.Endpoints;
using BookStore.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Database.
builder.Services.AddBookStoreDatabase(builder.Environment);

// Application services.
builder.Services.AddBookStoreServices();

// Authentication and security.
builder.Services.AddBookStoreJwt(builder.Configuration);
builder.Services.AddBookStoreCors(builder.Configuration);
builder.Services.AddBookStoreRateLimiting();

// Error Handler
builder.Services.AddBookStoreErrorHandling();

// Swagger.
builder.Services.AddBookStoreSwagger();

var app = builder.Build();

// Apply migrations and seed the database.
await DatabaseInitializer.InitializeAsync(app.Services);

// Development-only API documentation.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware.
app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("FrontendPolicy");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Routes.
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy"
}));

app.MapAuthEndpoints();
app.MapBookEndpoints();
app.MapAuthorEndpoints();
app.MapCategoryEndpoints();
app.MapPublisherEndpoints();
app.MapUserEndpoints();

app.Run();

// app.MapGet("/health", () => "Hello World!");
