using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Exceptions;
using Movie.Core.Rules;
using Movie.Services.Mapping;

namespace Movie.Services;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _uow;

    public ReviewService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PagedResult<ReviewDto>> GetReviewsForMovieAsync(int movieId, PagingParameters paging)
    {
        await EnsureMovieExistsAsync(movieId);
        var (reviews, totalItems) = await _uow.Reviews.GetForMovieAsync(movieId, paging);
        return new PagedResult<ReviewDto>(reviews.Select(r => r.ToReviewDto()), totalItems, paging);
    }

    public async Task<ReviewDto> GetReviewAsync(int id)
    {
        var review = await GetReviewOrThrowAsync(id);
        return review.ToReviewDto();
    }

    public Task<ReviewDto> CreateReviewAsync(int movieId, ReviewCreateDto dto) =>
        _uow.ExecuteSerializableAsync(async () =>
        {
            var movie = await _uow.Movies.GetAsync(movieId)
                ?? throw new NotFoundException($"Movie with id {movieId} was not found.");

            // Filmens ålder avgör vilken gräns som gäller när en ny recension läggs till.
            var maxReviews = MovieRules.MaxReviewsFor(movie.Year);
            if (await _uow.Reviews.CountForMovieAsync(movieId) >= maxReviews)
            {
                var reason = MovieRules.IsOld(movie.Year)
                    ? $"a movie older than {MovieRules.OldMovieAgeInYears} years can have at most {maxReviews} reviews"
                    : $"a movie can have at most {maxReviews} reviews";
                throw new BadRequestException($"\"{movie.Title}\" already has the maximum number of reviews: {reason}.");
            }

            var review = dto.ToEntity(movieId);
            _uow.Reviews.Add(review);
            await _uow.CompleteAsync();
            return review.ToReviewDto();
        });

    public async Task DeleteReviewAsync(int id)
    {
        var review = await GetReviewOrThrowAsync(id);
        _uow.Reviews.Remove(review);
        await _uow.CompleteAsync();
    }

    // Regel 4 (extra): en film som nyss blivit äldre än 20 år kan ha för många recensioner.
    // De nyaste behålls och de äldsta tas bort.
    public async Task<int> RemoveExcessReviewsFromOldMoviesAsync()
    {
        var lastOldYear = DateTime.UtcNow.Year - MovieRules.OldMovieAgeInYears - 1;
        var movies = await _uow.Movies.GetOldMoviesWithTooManyReviewsAsync(lastOldYear, MovieRules.MaxReviewsForOldMovie);

        var removed = 0;
        foreach (var movie in movies)
        {
            var oldestExtra = movie.Reviews
                .OrderByDescending(r => r.Id)                 // Nyast först (högre id = tillagd senare).
                .Skip(MovieRules.MaxReviewsForOldMovie)       // Behåll de 5 nyaste...
                .ToList();                                    // ...resten är de äldsta.

            foreach (var review in oldestExtra)
            {
                _uow.Reviews.Remove(review);
                removed++;
            }
        }

        await _uow.CompleteAsync();
        return removed;
    }

    private async Task EnsureMovieExistsAsync(int movieId)
    {
        if (!await _uow.Movies.AnyAsync(movieId))
        {
            throw new NotFoundException($"Movie with id {movieId} was not found.");
        }
    }

    private async Task<Review> GetReviewOrThrowAsync(int id)
    {
        return await _uow.Reviews.GetAsync(id)
            ?? throw new NotFoundException($"Review with id {id} was not found.");
    }
}
