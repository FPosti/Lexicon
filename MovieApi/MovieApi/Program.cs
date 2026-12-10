using Microsoft.EntityFrameworkCore;
using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Data;
using Movie.Data.Repositories;
using Movie.Services;
using MovieApi.BackgroundServices;
using MovieApi.ExceptionHandling;
using MovieApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Här kopplas appen till SQL Server och till de tjänster som används vid varje anrop.
builder.Services.AddDbContext<MovieApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MovieApiContext")
        ?? throw new InvalidOperationException("Connection string 'MovieApiContext' not found.")));

// Scoped betyder att samma instans återanvänds inom ett HTTP-anrop.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IServiceManager, ServiceManager>();

// Valfritt (Del 6.6): kontrollerar var tionde minut om gamla filmer har för många recensioner.
builder.Services.AddHostedService<OldMovieReviewCleanupService>();

builder.Services.AddControllers(options =>
    {
        // Svara med 406 om klienten bara godtar ett format som API:t saknar.
        options.ReturnHttpNotAcceptable = true;
    })
    // Tala om för ASP.NET Core i vilket projekt våra controllers finns.
    .AddApplicationPart(typeof(Movie.Presentation.AssemblyReference).Assembly);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Felhanteraren placeras först så att den kan fånga fel från stegen som följer.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // I utvecklingsläget publiceras API-beskrivningen och databasen får exempeldata.
    app.MapOpenApi();

    // Swagger UI på /swagger, som läser den inbyggda API-beskrivningen.
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MovieApi v1"));

    await app.SeedDataAsync();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
