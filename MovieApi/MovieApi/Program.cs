using Asp.Versioning;
using Asp.Versioning.OpenApi.Transformers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Data;
using Movie.Data.Identity;
using Movie.Data.Repositories;
using Movie.Services;
using Movie.Services.Security;
using MovieApi.BackgroundServices;
using MovieApi.ExceptionHandling;
using MovieApi.Extensions;
using MovieApi.OpenApi;
using System.Text.Json.Serialization;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Här kopplas appen till SQL Server och till de tjänster som används vid varje anrop.
        builder.Services.AddDbContext<MovieApiContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MovieApiContext")
                ?? throw new InvalidOperationException("Connection string 'MovieApiContext' not found.")));

        // Scoped betyder att samma instans återanvänds inom ett HTTP-anrop.
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IServiceManager, ServiceManager>();
        builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();

        // Identity hanterar användare, roller och hashade lösenord.
        builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<MovieApiContext>();

        // Samma inställningar används när en token skapas och när den kontrolleras.
        var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
        jwtSettings.Validate();
        builder.Services.AddSingleton(jwtSettings);
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ITokenService, TokenService>();

        // Läser "Authorization: Bearer <token>" och svarar med 401 om token saknas eller är ogiltig.
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    // Standard är 5 extra minuter. Här slutar token gälla exakt när den går ut.
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(jwtSettings.KeyBytes)
                };
            });
        builder.Services.AddAuthorization();

        // Valfritt (Del 6.6): kontrollerar var tionde minut om gamla filmer har för många recensioner.
        builder.Services.AddHostedService<OldMovieReviewCleanupService>();

        builder.Services.AddControllers(options =>
            {
                // Svara med 406 om klienten bara godtar ett format som API:t saknar.
                options.ReturnHttpNotAcceptable = true;

                // API:t använder bara JSON. PATCH har en egen [Consumes] som går före.
                options.Filters.Add(new ConsumesAttribute("application/json"));
                options.OutputFormatters.RemoveType<StringOutputFormatter>();
                foreach (var formatter in options.OutputFormatters.OfType<SystemTextJsonOutputFormatter>())
                {
                    formatter.SupportedMediaTypes.Remove("text/json");
                }
            })
            // Tala om för ASP.NET Core i vilket projekt våra controllers finns.
            .AddApplicationPart(typeof(Movie.Presentation.AssemblyReference).Assembly);

        // Beskriv tal som enbart tal i OpenAPI, så att Swagger UI kan skicka id-värden.
        builder.Services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        // API-versionering: versionen läses från URL:en, till exempel /api/v1/movies.
        builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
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
            .AddOpenApi(options =>
            {
                // Läs XML-kommentarerna från projekten med controllers och DTO:er,
                // så att våra /// <summary>-texter syns i Swagger UI.
                foreach (var projectName in new[] { "Movie.Presentation", "Movie.Core" })
                {
                    var xmlFile = $"{projectName}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    var xmlComments = new XmlCommentsTransformer(xmlPath);

                    options.Document.AddDocumentTransformer(xmlComments);
                    options.Document.AddOperationTransformer(xmlComments);
                    options.Document.AddSchemaTransformer(xmlComments);
                }

                // Måste ligga efter XML-kommentarerna, eftersom den ersätter deras text för filter och sidor.
                options.Document.AddOperationTransformer(new QueryParameterDescriptionTransformer(
                    Path.Combine(AppContext.BaseDirectory, "Movie.Core.xml")));

                // ASP.NET Core räknar även "application/*+json" som JSON. Ta bort det, så att formulären bara visar ett val.
                options.Document.AddOperationTransformer((operation, _, _) =>
                {
                    operation.RequestBody?.Content?.Remove("application/*+json");
                    return Task.CompletedTask;
                });

                var bearerSecurity = new BearerSecurityTransformer();
                options.Document.AddDocumentTransformer(bearerSecurity);
                options.Document.AddOperationTransformer(bearerSecurity);
            });

        var app = builder.Build();

        // Felhanteraren placeras först så att den kan fånga fel från stegen som följer.
        app.UseExceptionHandler();

        await app.SeedIdentityAsync();

        if (app.Environment.IsDevelopment())
        {
            // I utvecklingsläget publiceras API-beskrivningen och databasen får exempeldata.
            // Ett OpenAPI-dokument per version: /openapi/v1.json, /openapi/v2.json och så vidare.
            app.MapOpenApi().WithDocumentPerVersion();

            // Swagger UI på /swagger. Listan byggs från de versioner som finns,
            // så en ny version dyker upp i rullistan utan att den här koden behöver ändras.
            app.UseSwaggerUI(options =>
            {
                // Dölj listan "Schemas" längst ner. Varje endpoint visar redan sina egna datatyper.
                options.DefaultModelsExpandDepth(-1);

                foreach (var description in app.DescribeApiVersions())
                {
                    options.SwaggerEndpoint($"/openapi/{description.GroupName}.json", $"MovieApi {description.GroupName}");
                }
            });

            await app.SeedDataAsync();
        }
        app.UseHttpsRedirection();
        // Först vem användaren är, sedan vad användaren får göra.
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}