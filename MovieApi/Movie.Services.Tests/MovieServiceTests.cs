using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Exceptions;
using Movie.Services.Tests.Fakes;

namespace Movie.Services.Tests;

public class MovieServiceTests
{
    private readonly FakeUnitOfWork _uow = new();
    private readonly MovieService _service;

    // xUnit skapar en ny testklass för varje test. Varje test börjar därför med egna listor.
    public MovieServiceTests()
    {
        _uow.FakeGenres.Genres.Add(new Genre { Id = 1, Name = "Drama" });
        _uow.FakeGenres.Genres.Add(new Genre { Id = 8, Name = "Documentary" });
        _service = new MovieService(_uow);
    }

    private static MovieCreateDto NewMovie(string title = "New Movie", int genreId = 1, decimal budget = 100)
    {
        return new MovieCreateDto
        {
            Title = title,
            Year = 2020,
            Duration = 100,
            GenreId = genreId,
            Synopsis = "A synopsis",
            Language = "English",
            Budget = budget
        };
    }

    [Fact]
    public async Task CreateMovieAsync_ValidMovie_SavesAndReturnsDto()
    {
        // Förbered testdata (Arrange).
        var dto = NewMovie(title: "Brand New");

        // Kör metoden som testas (Act).
        var result = await _service.CreateMovieAsync(dto);

        // Kontrollera svaret och att tjänsten sparade (Assert).
        Assert.Equal("Brand New", result.Title);
        Assert.Equal("Drama", result.Genre);
        Assert.Single(_uow.FakeMovies.Movies);
        Assert.Equal(1, _uow.SaveCount);
    }

    [Fact]
    public async Task CreateMovieAsync_DuplicateTitle_ThrowsConflict()
    {
        _uow.FakeMovies.Movies.Add(new VideoMovie { Id = 1, Title = "Inception", GenreId = 1 });

        // Titeln är redan upptagen även när den skrivs med stora bokstäver.
        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateMovieAsync(NewMovie(title: "INCEPTION")));
        Assert.Equal(0, _uow.SaveCount);
    }

    [Fact]
    public async Task CreateMovieAsync_UnknownGenre_ThrowsBadRequest()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _service.CreateMovieAsync(NewMovie(genreId: 99)));
        Assert.Empty(_uow.FakeMovies.Movies);
        Assert.Equal(0, _uow.SaveCount);
    }

    [Fact]
    public async Task CreateMovieAsync_DocumentaryOverBudget_ThrowsBadRequest()
    {
        var dto = NewMovie(genreId: 8, budget: 1_000_001);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() => _service.CreateMovieAsync(dto));
        Assert.Contains("documentary", ex.Message);
        Assert.Empty(_uow.FakeMovies.Movies);
        Assert.Equal(0, _uow.SaveCount);
    }

    [Fact]
    public async Task CreateMovieAsync_DocumentaryAtMaxBudget_IsAllowed()
    {
        var result = await _service.CreateMovieAsync(NewMovie(genreId: 8, budget: 1_000_000));

        Assert.Equal("Documentary", result.Genre);
    }

    [Fact]
    public async Task GetMovieAsync_UnknownId_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetMovieAsync(42));
    }

    [Fact]
    public async Task PatchMovieAsync_ValidChanges_SavesMovieAndDetailsTogether()
    {
        var created = await _service.CreateMovieAsync(NewMovie(genreId: 8));

        var saved = await _service.PatchMovieAsync(created.Id, dto =>
        {
            dto.Title = "Edited documentary";
            Assert.NotNull(dto.Details);
            dto.Details.Budget = 950_000;
            return true;
        });

        Assert.True(saved);
        var movie = Assert.Single(_uow.FakeMovies.Movies);
        Assert.Equal("Edited documentary", movie.Title);
        Assert.NotNull(movie.MovieDetails);
        Assert.Equal(950_000m, movie.MovieDetails.Budget);
        Assert.Equal(2, _uow.SaveCount);
    }

    [Fact]
    public async Task PatchMovieAsync_ValidationFails_DiscardsAllChanges()
    {
        var created = await _service.CreateMovieAsync(NewMovie());

        var saved = await _service.PatchMovieAsync(created.Id, dto =>
        {
            dto.Title = "Unsaved title";
            Assert.NotNull(dto.Details);
            dto.Details.Budget = -1;
            return false;
        });

        // En nekad patch ska lämna både titeln och budgeten som de var.
        Assert.False(saved);
        var movie = Assert.Single(_uow.FakeMovies.Movies);
        Assert.Equal("New Movie", movie.Title);
        Assert.NotNull(movie.MovieDetails);
        Assert.Equal(100m, movie.MovieDetails.Budget);
        Assert.Equal(1, _uow.SaveCount);
    }
}
