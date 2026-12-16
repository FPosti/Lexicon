using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Reports;

namespace Movie.Data.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly MovieApiContext _context;

    public ReportRepository(MovieApiContext context)
    {
        _context = context;
    }

    public async Task<List<GenreTopMoviesDto>> GetTop5PerGenreAsync()
    {
        // Hämta varje films genomsnittsbetyg från SQL Server. Filmer utan recensioner får 0.
        var rows = await _context.Movies
            .Select(movie => new
            {
                Genre = movie.Genre.Name,
                movie.Id,
                movie.Title,
                AverageRating = movie.Reviews.Average(review => (double?)review.Rating) ?? 0
            })
            .ToListAsync();

        // Gruppera sedan raderna i minnet och ta de fem högst rankade filmerna per genre.
        return rows
            .GroupBy(row => row.Genre)
            .Select(group => new GenreTopMoviesDto
            {
                Genre = group.Key,
                Movies = group.OrderByDescending(row => row.AverageRating)
                    .Take(5)
                    .Select(row => new MovieRatingDto
                    {
                        Genre = row.Genre,
                        Id = row.Id,
                        Title = row.Title,
                        AverageRating = row.AverageRating
                    })
                    .ToList()
            })
            .OrderBy(group => group.Genre)
            .ToList();
    }

    public Task<List<GenreRatingDto>> GetAverageRatingPerGenreAsync()
    {
        // SelectMany ger en rad per recension, så varje betyg väger lika i genrens snitt.
        return _context.Movies
            .SelectMany(movie => movie.Reviews, (movie, review) => new { Genre = movie.Genre.Name, review.Rating })
            .GroupBy(row => row.Genre)
            .Select(group => new GenreRatingDto
            {
                Genre = group.Key,
                AverageRating = group.Average(row => row.Rating),
                NumberOfReviews = group.Count()
            })
            .OrderByDescending(group => group.AverageRating)
            .ToListAsync();
    }

    public Task<List<ActorActivityDto>> GetMostActiveActorsAsync()
    {
        return _context.MovieActors
            .GroupBy(link => new { link.ActorId, link.Actor.Name })
            .Select(group => new ActorActivityDto
            {
                ActorId = group.Key.ActorId,
                Name = group.Key.Name,
                NumberOfMovies = group.Count()
            })
            .OrderByDescending(actor => actor.NumberOfMovies)
            .ThenBy(actor => actor.Name)
            .Take(5)
            .ToListAsync();
    }

    public Task<MovieReviewCountDto?> GetMovieWithMostReviewsAsync()
    {
        return _context.Movies
            .OrderByDescending(movie => movie.Reviews.Count)
            .Select(movie => new MovieReviewCountDto
            {
                Id = movie.Id,
                Title = movie.Title,
                NumberOfReviews = movie.Reviews.Count
            })
            .FirstOrDefaultAsync();
    }

    public Task<List<GenrePopularityDto>> GetPopularGenresAsync()
    {
        return _context.Genres
            .Select(genre => new GenrePopularityDto
            {
                Genre = genre.Name,
                NumberOfMovies = genre.Movies.Count
            })
            .OrderByDescending(genre => genre.NumberOfMovies)
            .ToListAsync();
    }

    public async Task<List<LongestMovieDto>> GetLongestMoviePerCountryAsync()
    {
        var movies = await _context.Movies
            .Where(movie => movie.Country != null)
            .Select(movie => new LongestMovieDto
            {
                Country = movie.Country!.Name,
                Id = movie.Id,
                Title = movie.Title,
                Duration = movie.Duration
            })
            .ToListAsync();

        return movies
            .GroupBy(movie => movie.Country)
            .Select(group => group.OrderByDescending(movie => movie.Duration).First())
            .OrderBy(movie => movie.Country)
            .ToList();
    }
}
