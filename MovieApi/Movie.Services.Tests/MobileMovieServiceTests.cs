using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Exceptions;
using Movie.Services.Tests.Fakes;

namespace Movie.Services.Tests;

public class MobileMovieServiceTests
{
    private readonly FakeUnitOfWork _uow = new();
    private readonly MobileMovieService _service;

    public MobileMovieServiceTests()
    {
        _service = new MobileMovieService(_uow);
    }

    private VideoMovie AddMovie(int id, params int[] ratings)
    {
        var movie = new VideoMovie
        {
            Id = id,
            Title = $"Movie {id}",
            Year = 2020,
            Genre = new Genre { Id = 1, Name = "Drama" },
            MovieDetails = new MovieDetails { Synopsis = "A synopsis", Language = "English", Budget = 100 }
        };
        _uow.FakeMovies.Movies.Add(movie);

        foreach (var rating in ratings)
        {
            var review = new Review { MovieId = id, ReviewerName = "Anna", Comment = "Bra", Rating = rating };
            _uow.FakeReviews.Add(review);
            movie.Reviews.Add(review);
        }

        return movie;
    }

    [Fact]
    public async Task GetMoviesAsync_SeveralMovies_ReturnsRatingForEachMovie()
    {
        AddMovie(1, 5, 4);
        AddMovie(2, 2);

        var result = await _service.GetMoviesAsync(new MovieQueryParameters());

        Assert.Collection(result.Data,
            first =>
            {
                Assert.Equal("Movie 1", first.Title);
                Assert.Equal("Drama", first.Genre);
                Assert.Equal(4.5, first.AverageRating);
                Assert.Equal(2, first.ReviewCount);
            },
            second =>
            {
                Assert.Equal(2, second.AverageRating);
                Assert.Equal(1, second.ReviewCount);
            });
    }

    [Fact]
    public async Task GetMoviesAsync_MovieWithoutReviews_HasNoAverage()
    {
        AddMovie(1);

        var result = await _service.GetMoviesAsync(new MovieQueryParameters());

        var card = Assert.Single(result.Data);
        Assert.Null(card.AverageRating);
        Assert.Equal(0, card.ReviewCount);
    }

    [Fact]
    public async Task GetMoviesAsync_SecondPage_KeepsTotalCount()
    {
        AddMovie(1);
        AddMovie(2);
        AddMovie(3);

        var result = await _service.GetMoviesAsync(new MovieQueryParameters { Page = 2, PageSize = 2 });

        Assert.Equal(3, Assert.Single(result.Data).Id);
        Assert.Equal(3, result.Meta.TotalItems);
        Assert.Equal(2, result.Meta.TotalPages);
    }

    [Theory]
    [InlineData(new[] { 5, 4, 4 }, 4.3)]        // 4,333... avrundas nedåt.
    [InlineData(new[] { 5, 5, 4 }, 4.7)]        // 4,666... avrundas uppåt.
    [InlineData(new[] { 5, 4, 4, 4 }, 4.3)]     // 4,25 ligger mitt emellan och avrundas uppåt.
    public async Task GetMovieAsync_RoundsAverageToOneDecimal(int[] ratings, double expected)
    {
        AddMovie(1, ratings);

        var result = await _service.GetMovieAsync(1);

        Assert.Equal(expected, result.AverageRating);
    }

    [Fact]
    public async Task GetMovieAsync_ManyReviews_ReturnsThreeLatestButCountsAll()
    {
        AddMovie(1, 1, 2, 3, 4, 5);

        var result = await _service.GetMovieAsync(1);

        // Recensionerna fick id 1 till 5, så de senaste är 5, 4 och 3.
        Assert.Equal([5, 4, 3], result.LatestReviews.Select(r => r.Id));
        Assert.Equal(5, result.ReviewCount);
        Assert.Equal(3, result.AverageRating);
    }

    [Fact]
    public async Task GetMovieAsync_IncludesDetailsAndActors()
    {
        var movie = AddMovie(1);
        movie.MovieActors.Add(new MovieActor { Actor = new Actor { Id = 7, Name = "Tom Hanks", BirthYear = 1956 } });

        var result = await _service.GetMovieAsync(1);

        Assert.Equal("A synopsis", result.Synopsis);
        Assert.Equal("Tom Hanks", Assert.Single(result.Actors).Name);
        Assert.Null(result.AverageRating);
        Assert.Empty(result.LatestReviews);
    }

    [Fact]
    public async Task GetMovieAsync_UnknownId_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetMovieAsync(42));
    }
}
