using Microsoft.EntityFrameworkCore;
using MovieApi.Extensions;
// 1. Create a "builder" for our web app
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MovieApiContext") ?? throw new InvalidOperationException("Connection string 'MovieApiContext' not found.");

builder.Services.AddDbContext<MovieApiContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
// 2. "I want to use controllers"
builder.Services.AddControllers();
// 3. "Describe my API in OpenAPI format"
builder.Services.AddOpenApi();

// 4. Build the app from the configuration
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // 5. Publish /openapi/v1.json (only in development)
    app.MapOpenApi();
    app.SeedData();
}

// 6. Redirect http -> https (when https is configured)
app.UseHttpsRedirection();
// 7. Check permissions (we don't use it, harmless)
app.UseAuthorization();
// 8. Connect URLs to controller methods
app.MapControllers();

// 9. Start listening for requests
app.Run();