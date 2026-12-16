using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Exceptions;
using Movie.Services.Tests.Fakes;

namespace Movie.Services.Tests;

public class ReviewServiceTests
{
    private readonly FakeUnitOfWork _uow = new();
    private readonly ReviewService _service;

    public ReviewServiceTests()
    {
        _service = new ReviewService(_uow);
    }

    private void AddMovieWithReviews(int movieId, int year, int reviewCount)
    {
        _uow.FakeMovies.Movies.Add(new VideoMovie { Id = movieId, Title = $"Movie {movieId}", Year = year });
        for (var i = 0; i < reviewCount; i++)
        {
            _uow.FakeReviews.Add(new Review { MovieId = movieId, ReviewerName = "ffsafR", Comment = "Cbfbfbdfbd", Rating = 3 });
        }
    }

    private static ReviewCreateDto NewReview() => new() { ReviewerName = "Anna", Comment = "toppen!", Rating = 5 };

    [Fact]
    public async Task CreateReviewAsync_NewMovieWithRoom_AddsReview()
    {
        AddMovieWithReviews(movieId: 1, year: DateTime.UtcNow.Year, reviewCount: 5);

        var result = await _service.CreateReviewAsync(1, NewReview());
        Assert.Equal("Anna", result.ReviewerName);
        Assert.Equal(6, _uow.FakeReviews.Reviews.Count);
        Assert.Equal(1, _uow.SaveCount);
    }

    [Fact]
    public async Task CreateReviewAsync_MovieAlreadyHas10Reviews_ThrowsBadRequest()
    {
        AddMovieWithReviews(movieId: 1, year: DateTime.UtcNow.Year, reviewCount: 10);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CreateReviewAsync(1, NewReview()));
        Assert.Equal(0, _uow.SaveCount);
    }

    [Fact]
    public async Task CreateReviewAsync_OldMovieAlreadyHas5Reviews_ThrowsBadRequest()
    {
        // Räkna från året då testet körs så att filmen alltid är över 20 år gammal.
        AddMovieWithReviews(movieId: 1, year: DateTime.UtcNow.Year - 30, reviewCount: 5);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CreateReviewAsync(1, NewReview()));
        Assert.Equal(0, _uow.SaveCount);
        Assert.Equal(5, _uow.FakeReviews.Reviews.Count);
    }

    [Fact]
    public async Task CreateReviewAsync_UnknownMovie_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateReviewAsync(99, NewReview()));
        Assert.Empty(_uow.FakeReviews.Reviews);
        Assert.Equal(0, _uow.SaveCount);
    }
}
