using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.DTOs.Mobile;
using Movie.Core.Exceptions;
using Movie.Services.Mapping;

namespace Movie.Services;

public class MobileMovieService : IMobileMovieService
{
    private const int MaxLatestReviews = 3;

    private readonly IUnitOfWork _uow;

    public MobileMovieService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PagedResult<MobileMovieCardDto>> GetMoviesAsync(MovieQueryParameters parameters)
    {
        var (items, totalItems) = await _uow.Movies.GetAllAsync(parameters);
        var movies = items.ToList();

        // Hämta betygen för alla filmer på sidan i en enda fråga.
        var ratings = await _uow.Reviews.GetRatingsByMovieAsync(movies.Select(m => m.Id).ToList());

        var cards = movies.Select(movie =>
        {
            var movieRatings = ratings[movie.Id].ToList();
            return movie.ToMobileMovieCardDto(CalculateAverage(movieRatings), movieRatings.Count);
        }).ToList();

        return new PagedResult<MobileMovieCardDto>(cards, totalItems, parameters);
    }

    public async Task<MobileMovieDto> GetMovieAsync(int id)
    {
        var movie = await _uow.Movies.GetWithDetailsAsync(id)
            ?? throw new NotFoundException($"Movie with id {id} was not found.");

        var averageRating = CalculateAverage(movie.Reviews.Select(r => r.Rating).ToList());
        // Den senaste recensionen har högst id.
        var latestReviews = movie.Reviews.OrderByDescending(r => r.Id).Take(MaxLatestReviews);

        return movie.ToMobileMovieDto(averageRating, latestReviews);
    }

    // Snittet avrundas till en decimal. En film utan recensioner har inget snitt.
    private static double? CalculateAverage(IReadOnlyCollection<int> ratings)
    {
        return ratings.Count == 0
            ? null
            : Math.Round(ratings.Average(), 1, MidpointRounding.AwayFromZero);
    }
}
