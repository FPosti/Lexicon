using Asp.Versioning;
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
// API-versionering: versionen läses från URL:en, till exempel /api/v1/movies.
builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        // Anrop utan version (till exempel /api/movies) behandlas som v1.
        options.AssumeDefaultVersionWhenUnspecified = true;
        // Svaret får headers som api-supported-versions.
        options.ReportApiVersions = true;
    })
    .AddMvc()
    // ApiExplorer grupperar endpoints per version (v1, v2) så att varje version får ett eget OpenAPI-dokument.
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    })
    // Registrerar OpenAPI så att varje API-version beskrivs i ett eget dokument.
    .AddOpenApi();

var app = builder.Build();

// Felhanteraren placeras först så att den kan fånga fel från stegen som följer.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // I utvecklingsläget publiceras API-beskrivningen och databasen får exempeldata.
    // Ett OpenAPI-dokument per version: /openapi/v1.json, /openapi/v2.json och så vidare.
    app.MapOpenApi().WithDocumentPerVersion();

    // Swagger UI på /swagger. Listan byggs från de versioner som finns,
    // så en ny version dyker upp i rullistan utan att den här koden behöver ändras.
    app.UseSwaggerUI(options =>
    {
        foreach (var description in app.DescribeApiVersions())
        {
            options.SwaggerEndpoint($"/openapi/{description.GroupName}.json", $"MovieApi {description.GroupName}");
        }
    });

    await app.SeedDataAsync();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
